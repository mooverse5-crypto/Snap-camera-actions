#pragma once

#include "CoreMinimal.h"
#include "GameFramework/PlayerController.h"
#include "RunwayRaidPlayerController.generated.h"

UCLASS()
class RUNWAYRAIDUE_API ARunwayRaidPlayerController : public APlayerController
{
    GENERATED_BODY()

public:
    ARunwayRaidPlayerController();
    virtual void PlayerTick(float DeltaSeconds) override;

private:
    bool WasActionDown = false;
};
