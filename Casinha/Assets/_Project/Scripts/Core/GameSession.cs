using System;
using UnityEngine;

namespace Casinha.Core
{
    public enum InteractionMode
    {
        Edit = 0,
        FirstPerson = 1,
        ThirdPerson = 2,
        Photo = 3
    }

    /// <summary>
    /// Estado de sessão compartilhado entre módulos de forma explícita (substitui campos soltos da God-Class Jogo).
    /// </summary>
    public sealed class GameSession
    {
        public static readonly string[] LotNames = { "Serra", "Rua", "Litoral" };

        public Casa ActiveCasa { get; set; } = new Casa();
        public CommandHistory History { get; } = new CommandHistory(128);

        public int Slot;
        public int Lot;
        public int Level;
        public InteractionMode Mode = InteractionMode.Edit;
        public bool InMenu = true;
        public bool Paused;
        public bool Cutaway;
        public bool ShowGrid = true;
        public bool Dirty;
        public bool SnapCaptureActive;

        public float AutosaveAt;
        public string Message = "";
        public float NotifyUntil;

        public Peca SelectedPiece;
        public Peca PreviewPiece;
        public Peca OriginalPiece;

        public string ActiveTool = "";
        public string PendingLinkParentId = "";
        public bool IsPlacing;
        public bool IsDragging;
        public bool IsCopying;
        public bool IsCurving;
        public bool IsTerrainTool;
        public bool IsRoomTool;
        public bool IsPlanView;
        public bool IsPickEntryMode;

        public float GridStep = 0.5f;
        public float BrushRadius = 2.5f;
        public float BrushDelta = 0.25f;

        public float FloorY => Level * Escala.Andar;

        public event Action HouseChanged;
        public event Action SelectionChanged;
        public event Action<string> Notified;

        public void Notify(string text)
        {
            Message = text;
            NotifyUntil = Time.unscaledTime + 3f;
            Notified?.Invoke(text);
        }

        public void MarkDirty()
        {
            Dirty = true;
            AutosaveAt = Time.unscaledTime + 6f;
            HouseChanged?.Invoke();
        }

        public void RaiseHouseChanged() => HouseChanged?.Invoke();
        public void RaiseSelectionChanged() => SelectionChanged?.Invoke();
    }
}
