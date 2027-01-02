#include "RunwayRaidHUD.h"

#include "RunwayRaidGameMode.h"
#include "Engine/Canvas.h"
#include "Engine/CanvasItem.h"
#include "Engine/Engine.h"
#include "Engine/Font.h"
#include "Engine/World.h"

void ARunwayRaidHUD::DrawHUD()
{
    Super::DrawHUD();
    if (!Canvas) return;

    const ARunwayRaidGameMode* Game = GetWorld() ? Cast<ARunwayRaidGameMode>(GetWorld()->GetAuthGameMode()) : nullptr;
    if (!Game) return;

    UFont* Font = GEngine ? GEngine->GetLargeFont() : nullptr;
    if (!Font) return;
    const float Width = Canvas->SizeX;
    const float Height = Canvas->SizeY;
    DrawText(Game->GetStatusText(), FColor(255, 222, 150), 26.0f, 20.0f, Font, 0.9f);

    FCanvasTileItem LeftPad(FVector2D(28.0f, Height - 178.0f), FVector2D(250.0f, 145.0f), FLinearColor(0.17f, 0.12f, 0.22f, 0.72f));
    LeftPad.BlendMode = SE_BLEND_Translucent;
    Canvas->DrawItem(LeftPad);
    DrawText(TEXT("TOUCH LEFT SIDE TO MOVE"), FColor::White, 42.0f, Height - 122.0f, Font, 0.65f);

    FCanvasTileItem Action(FVector2D(Width - 300.0f, Height - 150.0f), FVector2D(270.0f, 105.0f), FLinearColor(0.1f, 0.78f, 0.84f, 0.92f));
    Action.BlendMode = SE_BLEND_Translucent;
    Canvas->DrawItem(Action);
    DrawText(TEXT("GRAB / THROW"), FColor(22, 12, 25), Width - 280.0f, Height - 118.0f, Font, 0.8f);
    DrawText(TEXT("WASD / ARROWS + SPACE"), FColor(220, 210, 230), 28.0f, Height - 28.0f, Font, 0.55f);
}
