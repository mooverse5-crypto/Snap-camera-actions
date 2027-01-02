#pragma once

#include "CoreMinimal.h"
#include "GameFramework/HUD.h"
#include "RunwayRaidHUD.generated.h"

UCLASS()
class RUNWAYRAIDUE_API ARunwayRaidHUD : public AHUD
{
    GENERATED_BODY()

public:
    virtual void DrawHUD() override;
};
