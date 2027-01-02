#include "RunwayRaidPlayerController.h"

#include "RunwayRaidGameMode.h"
#include "Engine/Engine.h"
#include "Engine/World.h"
#include "InputCoreTypes.h"

ARunwayRaidPlayerController::ARunwayRaidPlayerController()
{
    PrimaryActorTick.bCanEverTick = true;
    bEnableTouchEvents = true;
    bEnableClickEvents = true;
}

void ARunwayRaidPlayerController::PlayerTick(float DeltaSeconds)
{
    Super::PlayerTick(DeltaSeconds);
    ARunwayRaidGameMode* Game = GetWorld() ? Cast<ARunwayRaidGameMode>(GetWorld()->GetAuthGameMode()) : nullptr;
    if (!Game) return;

    FVector2D Direction(
        (IsInputKeyDown(EKeys::D) || IsInputKeyDown(EKeys::Right) ? 1.0f : 0.0f)
        - (IsInputKeyDown(EKeys::A) || IsInputKeyDown(EKeys::Left) ? 1.0f : 0.0f),
        (IsInputKeyDown(EKeys::W) || IsInputKeyDown(EKeys::Up) ? 1.0f : 0.0f)
        - (IsInputKeyDown(EKeys::S) || IsInputKeyDown(EKeys::Down) ? 1.0f : 0.0f));

    int32 ViewWidth = 1280;
    int32 ViewHeight = 720;
    GetViewportSize(ViewWidth, ViewHeight);
    float TouchX = 0.0f;
    float TouchY = 0.0f;
    bool bActionDown = false;
    for (int32 Finger = 0; Finger < 10; ++Finger)
    {
        bool bPressed = false;
        float X = 0.0f;
        float Y = 0.0f;
        GetInputTouchState(static_cast<ETouchIndex::Type>(Finger), X, Y, bPressed);
        if (!bPressed) continue;
        if (X > ViewWidth * 0.72f && Y > ViewHeight * 0.55f)
        {
            bActionDown = true;
        }
        else if (X < ViewWidth * 0.55f)
        {
            TouchX += (X - ViewWidth * 0.27f) / (ViewWidth * 0.22f);
            TouchY += (ViewHeight * 0.73f - Y) / (ViewHeight * 0.22f);
        }
    }
    Direction += FVector2D(TouchX, TouchY);
    Game->MovePlayer(Direction.GetClampedToMaxSize(1.0f), DeltaSeconds);

    const bool bKeyboardAction = IsInputKeyDown(EKeys::Space);
    if ((bActionDown || bKeyboardAction) && !WasActionDown)
    {
        Game->GrabOrThrow();
    }
    WasActionDown = bActionDown || bKeyboardAction;
}
