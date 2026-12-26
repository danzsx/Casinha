using System;
using System.Collections.Generic;
using UnityEngine;

namespace Casinha.Core
{
    public interface IBuildCommand
    {
        string Label { get; }
        void Execute();
        void Undo();
    }

    /// <summary>
    /// Histórico de Undo/Redo baseado em Command Pattern (substitui os 64 snapshots JSON inteiros da alfa).
    /// </summary>
    public sealed class CommandHistory
    {
        readonly List<IBuildCommand> undoStack = new List<IBuildCommand>();
        readonly List<IBuildCommand> redoStack = new List<IBuildCommand>();
        readonly int maxCapacity;

        public int UndoCount => undoStack.Count;
        public int RedoCount => redoStack.Count;
        public bool CanUndo => undoStack.Count > 0;
        public bool CanRedo => redoStack.Count > 0;

        public CommandHistory(int maxCapacity = 128)
        {
            this.maxCapacity = Mathf.Max(1, maxCapacity);
        }

        public void Execute(IBuildCommand command)
        {
            if (command == null)
                return;
            command.Execute();
            undoStack.Add(command);
            if (undoStack.Count > maxCapacity)
                undoStack.RemoveAt(0);
            redoStack.Clear();
        }

        public void RecordExecuted(IBuildCommand command)
        {
            if (command == null)
                return;
            undoStack.Add(command);
            if (undoStack.Count > maxCapacity)
                undoStack.RemoveAt(0);
            redoStack.Clear();
        }

        public bool Undo(out string label)
        {
            if (undoStack.Count == 0)
            {
                label = "";
                return false;
            }

            int last = undoStack.Count - 1;
            var cmd = undoStack[last];
            undoStack.RemoveAt(last);
            cmd.Undo();
            redoStack.Add(cmd);
            label = cmd.Label;
            return true;
        }

        public bool Redo(out string label)
        {
            if (redoStack.Count == 0)
            {
                label = "";
                return false;
            }

            int last = redoStack.Count - 1;
            var cmd = redoStack[last];
            redoStack.RemoveAt(last);
            cmd.Execute();
            undoStack.Add(cmd);
            label = cmd.Label;
            return true;
        }

        public void Clear()
        {
            undoStack.Clear();
            redoStack.Clear();
        }
    }

    public sealed class BatchCommand : IBuildCommand
    {
        readonly List<IBuildCommand> commands;
        public string Label { get; }

        public BatchCommand(string label, List<IBuildCommand> commands)
        {
            Label = label;
            this.commands = commands ?? new List<IBuildCommand>();
        }

        public void Execute()
        {
            for (int i = 0; i < commands.Count; i++)
                commands[i].Execute();
        }

        public void Undo()
        {
            for (int i = commands.Count - 1; i >= 0; i--)
                commands[i].Undo();
        }
    }

    public sealed class AddPiecesCommand : IBuildCommand
    {
        readonly Casa casa;
        readonly List<Peca> pieces;
        public string Label { get; }

        public AddPiecesCommand(Casa casa, IEnumerable<Peca> pieces, string label = "Adicionar peça")
        {
            this.casa = casa;
            this.pieces = new List<Peca>();
            foreach (var p in pieces)
                this.pieces.Add(p);
            Label = label;
        }

        public void Execute()
        {
            foreach (var p in pieces)
                if (!casa.pieces.Contains(p))
                    casa.pieces.Add(p);
        }

        public void Undo()
        {
            for (int i = pieces.Count - 1; i >= 0; i--)
                casa.pieces.Remove(pieces[i]);
        }
    }

    public sealed class RemovePieceCommand : IBuildCommand
    {
        readonly Casa casa;
        readonly Peca removed;
        readonly int originalIndex;
        readonly List<Peca> unlinkedChildren = new List<Peca>();
        public string Label => "Remover " + (removed != null ? removed.k : "peça");

        public RemovePieceCommand(Casa casa, Peca target)
        {
            this.casa = casa;
            removed = target;
            originalIndex = casa.pieces.IndexOf(target);
            foreach (var p in casa.pieces)
                if (p.parent == target.id)
                    unlinkedChildren.Add(p);
        }

        public void Execute()
        {
            foreach (var child in unlinkedChildren)
            {
                child.parent = "";
                child.Touch();
            }
            casa.pieces.Remove(removed);
        }

        public void Undo()
        {
            if (!casa.pieces.Contains(removed))
            {
                int idx = Mathf.Clamp(originalIndex, 0, casa.pieces.Count);
                casa.pieces.Insert(idx, removed);
            }
            foreach (var child in unlinkedChildren)
            {
                child.parent = removed.id;
                child.Touch();
            }
        }
    }

    public sealed class ModifyPiecesCommand : IBuildCommand
    {
        readonly Casa casa;
        readonly List<(Peca target, Peca before, Peca after)> diffs;
        public string Label { get; }

        public ModifyPiecesCommand(Casa casa, List<(Peca target, Peca before, Peca after)> diffs, string label = "Alterar peça")
        {
            this.casa = casa;
            this.diffs = diffs;
            Label = label;
        }

        public void Execute()
        {
            foreach (var d in diffs)
                d.target.CopyFrom(d.after);
        }

        public void Undo()
        {
            for (int i = diffs.Count - 1; i >= 0; i--)
                diffs[i].target.CopyFrom(diffs[i].before);
        }
    }

    public sealed class AddTerrainStampCommand : IBuildCommand
    {
        readonly Casa casa;
        readonly Colina stamp;
        readonly List<(Peca plant, float oldY, float newY)> plantAdjustments;
        public string Label => "Modelar relevo";

        public AddTerrainStampCommand(Casa casa, Colina stamp, List<(Peca plant, float oldY, float newY)> plantAdjustments)
        {
            this.casa = casa;
            this.stamp = stamp;
            this.plantAdjustments = plantAdjustments ?? new List<(Peca, float, float)>();
        }

        public void Execute()
        {
            casa.relevo.Add(stamp);
            foreach (var adj in plantAdjustments)
            {
                adj.plant.pos.y = adj.newY;
                adj.plant.Touch();
            }
        }

        public void Undo()
        {
            casa.relevo.Remove(stamp);
            foreach (var adj in plantAdjustments)
            {
                adj.plant.pos.y = adj.oldY;
                adj.plant.Touch();
            }
        }
    }

    public sealed class SplitWallCommand : IBuildCommand
    {
        readonly Casa casa;
        readonly Peca original;
        readonly Peca beforeSnapshot;
        readonly Peca afterSnapshot;
        readonly Peca createdHalf;
        public string Label => "Dividir parede";

        public SplitWallCommand(Casa casa, Peca original, Peca beforeSnapshot, Peca afterSnapshot, Peca createdHalf)
        {
            this.casa = casa;
            this.original = original;
            this.beforeSnapshot = beforeSnapshot;
            this.afterSnapshot = afterSnapshot;
            this.createdHalf = createdHalf;
        }

        public void Execute()
        {
            original.CopyFrom(afterSnapshot);
            if (!casa.pieces.Contains(createdHalf))
                casa.pieces.Add(createdHalf);
        }

        public void Undo()
        {
            casa.pieces.Remove(createdHalf);
            original.CopyFrom(beforeSnapshot);
        }
    }
}
