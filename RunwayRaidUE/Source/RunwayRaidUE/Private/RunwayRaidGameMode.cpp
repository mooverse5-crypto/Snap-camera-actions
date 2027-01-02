#include "RunwayRaidGameMode.h"
#include "RunwayRaidHUD.h"
#include "RunwayRaidPlayerController.h"

#include "Camera/CameraActor.h"
#include "Components/SceneComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/StaticMesh.h"
#include "Engine/StaticMeshActor.h"
#include "Engine/World.h"
#include "GameFramework/PlayerController.h"
#include "Materials/Material.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "UObject/ConstructorHelpers.h"

namespace
{
    constexpr float ShowSeconds = 45.0f;
    constexpr float RaidSeconds = 60.0f;
    constexpr float MessSeconds = 25.0f;

    const FVector ModelStarts[] = {
        FVector(-65.0f, 130.0f, 0.0f),
        FVector(0.0f, 310.0f, 0.0f),
        FVector(65.0f, 500.0f, 0.0f)
    };

    const FVector RaiderStarts[] = {
        FVector(-320.0f, 0.0f, 0.0f),
        FVector(320.0f, 180.0f, 0.0f),
        FVector(-330.0f, 420.0f, 0.0f),
        FVector(330.0f, 640.0f, 0.0f),
        FVector(340.0f, 900.0f, 0.0f)
    };
}

ARunwayRaidGameMode::ARunwayRaidGameMode()
{
    PrimaryActorTick.bCanEverTick = true;
    DefaultPawnClass = nullptr;
    PlayerControllerClass = ARunwayRaidPlayerController::StaticClass();
    HUDClass = ARunwayRaidHUD::StaticClass();

    static ConstructorHelpers::FObjectFinder<UStaticMesh> CubeFinder(
        TEXT("/Engine/BasicShapes/Cube.Cube"));
    static ConstructorHelpers::FObjectFinder<UStaticMesh> SphereFinder(
        TEXT("/Engine/BasicShapes/Sphere.Sphere"));
    static ConstructorHelpers::FObjectFinder<UStaticMesh> CylinderFinder(
        TEXT("/Engine/BasicShapes/Cylinder.Cylinder"));
    static ConstructorHelpers::FObjectFinder<UMaterialInterface> BasicMaterialFinder(
        TEXT("/Engine/BasicShapes/BasicShapeMaterial.BasicShapeMaterial"));
    if (CubeFinder.Succeeded()) CubeMesh = CubeFinder.Object;
    if (SphereFinder.Succeeded()) SphereMesh = SphereFinder.Object;
    if (CylinderFinder.Succeeded()) CylinderMesh = CylinderFinder.Object;
    if (BasicMaterialFinder.Succeeded()) ModelMaterial = BasicMaterialFinder.Object;

    RaiderMaterial = UMaterial::GetDefaultMaterial(MD_Surface);
    GoldMaterial = ModelMaterial ? ModelMaterial : UMaterial::GetDefaultMaterial(MD_Surface);
    FlowerMaterial = GoldMaterial;
    Status = TEXT("Move on the left side; tap GRAB / THROW to raid the models.");
}

void ARunwayRaidGameMode::BeginPlay()
{
    Super::BeginPlay();
    BuildVenue();
    SpawnCast();

    if (UWorld* World = GetWorld())
    {
        ACameraActor* CameraActor = World->SpawnActor<ACameraActor>(
            FVector(0.0f, -980.0f, 1150.0f), FRotator(-45.0f, 90.0f, 0.0f));
        if (APlayerController* PC = World->GetFirstPlayerController())
        {
            PC->SetViewTarget(CameraActor);
            PC->bShowMouseCursor = true;
        }
    }

    EnterPhase(ERunwayRaidPhase::Show);
}

void ARunwayRaidGameMode::Tick(float DeltaSeconds)
{
    Super::Tick(DeltaSeconds);
    MatchTime += DeltaSeconds;
    PhaseElapsed += DeltaSeconds;
    const float Duration = Phase == ERunwayRaidPhase::Show ? ShowSeconds
        : Phase == ERunwayRaidPhase::Raid ? RaidSeconds : MessSeconds;
    if (PhaseElapsed >= Duration)
    {
        AdvancePhase();
    }

    for (FCharacter& Model : Models)
    {
        if (!IsValid(Model.Root) || Model.Hearts <= 0) continue;
        if (Phase == ERunwayRaidPhase::Show)
        {
            const float Walk = MatchTime * 75.0f + Model.WalkOffset;
            FVector Position = Model.Home;
            Position.Y += FMath::Sin(Walk / 100.0f) * 145.0f;
            Model.Root->SetActorLocation(Position);
            Model.Root->SetActorRotation(FRotator(0.0f, FMath::Cos(Walk / 100.0f) < 0.0f ? 180.0f : 0.0f, 0.0f));
        }
    }

    if (Phase != ERunwayRaidPhase::Raid) return;
    for (FCharacter& Raider : Raiders)
    {
        if (!IsValid(Raider.Root) || MatchTime < Raider.StunnedUntil) continue;
        const int32 TargetIndex = NearestStandingModel(Raider.Root->GetActorLocation());
        if (TargetIndex == INDEX_NONE) continue;
        FCharacter& Target = Models[TargetIndex];
        FVector ToTarget = Target.Root->GetActorLocation() - Raider.Root->GetActorLocation();
        ToTarget.Z = 0.0f;
        if (ToTarget.Size() > 105.0f)
        {
            Raider.Root->AddActorWorldOffset(ToTarget.GetSafeNormal() * 115.0f * DeltaSeconds);
            Raider.Root->SetActorRotation(ToTarget.Rotation());
        }
        else if (MatchTime >= Raider.NextAttack)
        {
            DamageModel(TargetIndex);
            Raider.NextAttack = MatchTime + 2.8f;
        }
    }
}

void ARunwayRaidGameMode::BuildVenue()
{
    const auto Box = [this](const FString& Name, FVector Position, FVector Scale, FLinearColor Color)
    {
        AActor* Prop = AddPrimitive(Name, CubeMesh, Position, Scale, GoldMaterial);
        if (UStaticMeshComponent* Mesh = Prop ? Prop->FindComponentByClass<UStaticMeshComponent>() : nullptr)
        {
            const FLinearColor ColorCopy = Color;
            UMaterialInstanceDynamic* DynamicMaterial = UMaterialInstanceDynamic::Create(GoldMaterial, Mesh);
            DynamicMaterial->SetVectorParameterValue(TEXT("Color"), ColorCopy);
            DynamicMaterial->SetVectorParameterValue(TEXT("BaseColor"), ColorCopy);
            Mesh->SetMaterial(0, DynamicMaterial);
        }
    };

    Box(TEXT("Venue Floor"), FVector(0, 400, -35), FVector(14, 21, 0.7f), FLinearColor(0.045f, 0.035f, 0.075f));
    Box(TEXT("Runway"), FVector(0, 400, -12), FVector(2.7f, 14, 0.35f), FLinearColor(0.1f, 0.08f, 0.14f));
    Box(TEXT("Gold Runway Edge L"), FVector(-142, 400, 0), FVector(0.08f, 14, 0.08f), FLinearColor(0.95f, 0.65f, 0.2f));
    Box(TEXT("Gold Runway Edge R"), FVector(142, 400, 0), FVector(0.08f, 14, 0.08f), FLinearColor(0.95f, 0.65f, 0.2f));
    Box(TEXT("Back Screen"), FVector(0, 1220, 270), FVector(8.5f, 0.3f, 4.2f), FLinearColor(0.05f, 0.65f, 0.8f));

    for (const float Side : {-1.0f, 1.0f})
    {
        Box(TEXT("Queue Rope"), FVector(Side * 205.0f, 400.0f, 90.0f), FVector(0.07f, 14.0f, 0.07f), FLinearColor(0.95f, 0.7f, 0.25f));
        for (int32 Index = 0; Index < 8; ++Index)
        {
            Box(TEXT("Queue Post"), FVector(Side * 205.0f, -200.0f + Index * 170.0f, 45.0f),
                FVector(0.12f, 0.12f, 1.0f), FLinearColor(0.95f, 0.68f, 0.24f));
        }
    }

    FRandomStream Random(60421);
    const FLinearColor PetalColors[] = {
        FLinearColor(0.04f, 0.8f, 0.95f), FLinearColor(0.14f, 0.5f, 0.95f),
        FLinearColor(0.16f, 0.92f, 0.84f)
    };
    for (int32 Index = 0; Index < 60; ++Index)
    {
        const float Side = Index % 2 == 0 ? -1.0f : 1.0f;
        AddFlower(FVector(Side * Random.FRandRange(260.0f, 580.0f),
            Random.FRandRange(-200.0f, 1200.0f), 5.0f),
            PetalColors[Random.RandRange(0, static_cast<int32>(UE_ARRAY_COUNT(PetalColors)) - 1)],
            Random.FRandRange(18.0f, 34.0f));
    }
}

void ARunwayRaidGameMode::SpawnCast()
{
    const auto BuildPerson = [this](const FString& Name, const FVector& Position,
        float Scale, const FLinearColor& Color, bool bRaider) -> AActor*
    {
        UWorld* World = GetWorld();
        if (!World) return nullptr;
        AActor* Root = World->SpawnActor<AActor>(Position, FRotator::ZeroRotator);
        if (!Root) return nullptr;
        Root->Tags.Add(FName(*Name));

        const FLinearColor Skin = bRaider ? FLinearColor(0.08f, 0.035f, 0.09f) : Color;
        const auto Part = [this, Root, Scale, Skin](const FString& PartName, UStaticMesh* Mesh,
            const FVector& Offset, const FVector& Size, const FLinearColor& Tint)
        {
            UStaticMeshComponent* Component = NewObject<UStaticMeshComponent>(Root);
            Component->SetStaticMesh(Mesh);
            Component->SetRelativeLocation(Offset * Scale);
            Component->SetRelativeScale3D(Size * Scale);
            Component->SetCollisionEnabled(ECollisionEnabled::NoCollision);
            Component->SetMobility(EComponentMobility::Movable);
            UMaterialInterface* ParentMaterial = ModelMaterial ? ModelMaterial : UMaterial::GetDefaultMaterial(MD_Surface);
            UMaterialInstanceDynamic* DynamicMaterial = UMaterialInstanceDynamic::Create(ParentMaterial, Component);
            DynamicMaterial->SetVectorParameterValue(TEXT("Color"), Tint);
            DynamicMaterial->SetVectorParameterValue(TEXT("BaseColor"), Tint);
            Component->SetMaterial(0, DynamicMaterial);
            Component->ComponentTags.Add(FName(*PartName));
            Root->AddInstanceComponent(Component);
            Component->RegisterComponent();
            Component->AttachToComponent(Root->GetRootComponent(), FAttachmentTransformRules::KeepRelativeTransform);
        };

        USceneComponent* SceneRoot = NewObject<USceneComponent>(Root);
        Root->SetRootComponent(SceneRoot);
        SceneRoot->RegisterComponent();
        Part(TEXT("Body"), CubeMesh, FVector(0, 0, 92), FVector(38, 29, 70), Skin);
        Part(TEXT("Head"), SphereMesh, FVector(0, 0, 177), FVector(48, 42, 48), bRaider ? FLinearColor(0.12f, 0.06f, 0.15f) : FLinearColor(0.92f, 0.78f, 0.65f));
        Part(TEXT("Hair"), SphereMesh, FVector(0, -2, 198), FVector(51, 45, 28), bRaider ? FLinearColor(0.95f, 0.67f, 0.18f) : FLinearColor(0.06f, 0.035f, 0.08f));
        Part(TEXT("LeftLeg"), CylinderMesh, FVector(-18, 0, 38), FVector(13, 13, 54), Skin);
        Part(TEXT("RightLeg"), CylinderMesh, FVector(18, 0, 38), FVector(13, 13, 54), Skin);
        Part(TEXT("LeftArm"), CylinderMesh, FVector(-43, 0, 105), FVector(12, 12, 60), Skin);
        Part(TEXT("RightArm"), CylinderMesh, FVector(43, 0, 105), FVector(12, 12, 60), Skin);
        if (bRaider)
        {
            Part(TEXT("RaiderBadge"), SphereMesh, FVector(0, -37, 135), FVector(18, 8, 18), FLinearColor(1.0f, 0.18f, 0.25f));
        }
        return Root;
    };

    for (int32 Index = 0; Index < UE_ARRAY_COUNT(ModelStarts); ++Index)
    {
        FCharacter Model;
        Model.Home = ModelStarts[Index];
        Model.WalkOffset = Index * 1.7f;
        Model.Root = BuildPerson(FString::Printf(TEXT("Runway Model %d"), Index + 1),
            Model.Home, 1.0f, FLinearColor(0.18f, 0.82f, 0.9f), false);
        Models.Add(Model);
    }
    for (int32 Index = 0; Index < UE_ARRAY_COUNT(RaiderStarts); ++Index)
    {
        FCharacter Raider;
        Raider.Home = RaiderStarts[Index];
        Raider.WalkOffset = Index * 0.9f;
        Raider.Root = BuildPerson(FString::Printf(TEXT("Golden Static %d"), Index + 1),
            Raider.Home, 0.84f, FLinearColor::White, true);
        Raiders.Add(Raider);
    }
    PlayerActor = BuildPerson(TEXT("Player"), FVector(-440, 900, 0), 0.75f, FLinearColor(0.35f, 0.85f, 1.0f), false);
}

AActor* ARunwayRaidGameMode::AddPrimitive(const FString& Name, UStaticMesh* Mesh,
    const FVector& Location, const FVector& Scale, UMaterialInterface* Material, AActor* Parent)
{
    UWorld* World = GetWorld();
    if (!World || !Mesh) return nullptr;
    AStaticMeshActor* Actor = World->SpawnActor<AStaticMeshActor>(Location, FRotator::ZeroRotator);
    if (!Actor) return nullptr;
    Actor->Tags.Add(FName(*Name));
    Actor->GetStaticMeshComponent()->SetStaticMesh(Mesh);
    Actor->GetStaticMeshComponent()->SetWorldScale3D(Scale);
    UMaterialInterface* ParentMaterial = Material ? Material : UMaterial::GetDefaultMaterial(MD_Surface);
    UMaterialInstanceDynamic* DynamicMaterial = UMaterialInstanceDynamic::Create(ParentMaterial, Actor->GetStaticMeshComponent());
    DynamicMaterial->SetVectorParameterValue(TEXT("Color"), FLinearColor::White);
    DynamicMaterial->SetVectorParameterValue(TEXT("BaseColor"), FLinearColor::White);
    Actor->GetStaticMeshComponent()->SetMaterial(0, DynamicMaterial);
    Actor->GetStaticMeshComponent()->SetCollisionEnabled(ECollisionEnabled::NoCollision);
    if (Parent) Actor->AttachToActor(Parent, FAttachmentTransformRules::KeepWorldTransform);
    return Actor;
}

void ARunwayRaidGameMode::AddFlower(const FVector& Location, const FLinearColor& Color, float Size)
{
    for (int32 Petal = 0; Petal < 5; ++Petal)
    {
        const float Angle = 2.0f * PI * Petal / 5.0f;
        const FVector Offset(FMath::Cos(Angle) * Size * 0.65f, FMath::Sin(Angle) * Size * 0.65f, Size * 0.45f);
        AActor* FlowerPetal = AddPrimitive(TEXT("Cyan Flower Petal"), SphereMesh, Location + Offset,
            FVector(Size, Size * 0.45f, Size * 0.5f), FlowerMaterial);
        if (FlowerPetal)
        {
            FlowerPetal->GetRootComponent()->SetMobility(EComponentMobility::Static);
            FlowerPetal->FindComponentByClass<UStaticMeshComponent>()->SetVectorParameterValueOnMaterials(TEXT("BaseColor"), Color);
        }
    }
    AddPrimitive(TEXT("Flower Center"), SphereMesh, Location + FVector(0, 0, Size * 0.6f),
        FVector(Size * 0.4f), GoldMaterial);
    AddPrimitive(TEXT("Flower Stem"), CylinderMesh, Location + FVector(0, 0, 45),
        FVector(3.0f, 3.0f, 45.0f), ModelMaterial);
}

void ARunwayRaidGameMode::EnterPhase(ERunwayRaidPhase NewPhase)
{
    Phase = NewPhase;
    PhaseElapsed = 0.0f;
    if (Phase == ERunwayRaidPhase::Show)
    {
        HeldRaider = INDEX_NONE;
        for (int32 Index = 0; Index < Models.Num(); ++Index)
        {
            Models[Index].Hearts = 3;
            Models[Index].SafeUntil = 0.0f;
            if (IsValid(Models[Index].Root))
            {
                Models[Index].Root->SetActorLocation(Models[Index].Home);
                Models[Index].Root->SetActorRotation(FRotator::ZeroRotator);
                Models[Index].Root->SetActorHiddenInGame(false);
            }
        }
        for (FCharacter& Raider : Raiders)
        {
            Raider.StunnedUntil = 0.0f;
            Raider.NextAttack = 0.0f;
            if (IsValid(Raider.Root)) Raider.Root->SetActorLocation(Raider.Home);
        }
        Status = TEXT("The show is on. Keep the models standing when the raid starts.");
    }
    else if (Phase == ERunwayRaidPhase::Raid)
    {
        Status = TEXT("Raid time! Move left; tap GRAB / THROW near a raider.");
    }
    else
    {
        if (StandingModels() > 0)
        {
            ++ModelWins;
            Status = FString::Printf(TEXT("MODELS WIN! %d made it through."), StandingModels());
        }
        else
        {
            ++StaticWins;
            Status = TEXT("GOLDEN STATIC WINS! The runway was cleared.");
        }
    }
}

void ARunwayRaidGameMode::AdvancePhase()
{
    if (Phase == ERunwayRaidPhase::Show) EnterPhase(ERunwayRaidPhase::Raid);
    else if (Phase == ERunwayRaidPhase::Raid) EnterPhase(ERunwayRaidPhase::Mess);
    else EnterPhase(ERunwayRaidPhase::Show);
}

int32 ARunwayRaidGameMode::StandingModels() const
{
    int32 Count = 0;
    for (const FCharacter& Model : Models) if (Model.Hearts > 0) ++Count;
    return Count;
}

int32 ARunwayRaidGameMode::NearestStandingModel(const FVector& From) const
{
    int32 BestIndex = INDEX_NONE;
    float BestDistance = TNumericLimits<float>::Max();
    for (int32 Index = 0; Index < Models.Num(); ++Index)
    {
        const FCharacter& Model = Models[Index];
        if (Model.Hearts <= 0 || !IsValid(Model.Root)) continue;
        const float Distance = FVector::DistSquared2D(From, Model.Root->GetActorLocation());
        if (Distance < BestDistance)
        {
            BestDistance = Distance;
            BestIndex = Index;
        }
    }
    return BestIndex;
}

void ARunwayRaidGameMode::DamageModel(int32 ModelIndex)
{
    if (!Models.IsValidIndex(ModelIndex)) return;
    FCharacter& Model = Models[ModelIndex];
    if (!IsValid(Model.Root) || Model.Hearts <= 0 || MatchTime < Model.SafeUntil) return;
    --Model.Hearts;
    Model.SafeUntil = MatchTime + 1.0f;
    if (Model.Hearts <= 0)
    {
        Model.Root->SetActorRotation(FRotator(0.0f, 0.0f, 70.0f));
        Status = FString::Printf(TEXT("A model is out! %d remain."), StandingModels());
    }
    else if (Model.Hearts == 1)
    {
        Status = TEXT("A model lost a heart. Keep the raiders away!");
    }
}

void ARunwayRaidGameMode::MovePlayer(const FVector2D& Direction, float DeltaSeconds)
{
    if (!IsValid(PlayerActor) || Direction.IsNearlyZero()) return;
    FVector Delta(Direction.X, Direction.Y, 0.0f);
    PlayerActor->AddActorWorldOffset(Delta.GetClampedToMaxSize(1.0f) * 420.0f * DeltaSeconds);
    FVector Position = PlayerActor->GetActorLocation();
    Position.X = FMath::Clamp(Position.X, -460.0f, 460.0f);
    Position.Y = FMath::Clamp(Position.Y, -150.0f, 1120.0f);
    PlayerActor->SetActorLocation(Position);
}

void ARunwayRaidGameMode::GrabOrThrow()
{
    if (Phase != ERunwayRaidPhase::Raid || !IsValid(PlayerActor))
    {
        Status = TEXT("The runway opens during the raid.");
        return;
    }
    if (HeldRaider == INDEX_NONE)
    {
        float BestDistance = 300.0f;
        for (int32 Index = 0; Index < Raiders.Num(); ++Index)
        {
            const FCharacter& Raider = Raiders[Index];
            if (!IsValid(Raider.Root) || MatchTime < Raider.StunnedUntil) continue;
            const float Distance = FVector::Dist2D(PlayerActor->GetActorLocation(), Raider.Root->GetActorLocation());
            if (Distance < BestDistance)
            {
                HeldRaider = Index;
                BestDistance = Distance;
            }
        }
        Status = HeldRaider == INDEX_NONE ? TEXT("Move close to a raider to grab it.") : TEXT("Raider grabbed! Tap again to throw.");
        return;
    }

    const int32 Target = NearestStandingModel(PlayerActor->GetActorLocation());
    if (Target == INDEX_NONE)
    {
        Status = TEXT("There are no standing models left.");
        HeldRaider = INDEX_NONE;
        return;
    }
    FCharacter& Raider = Raiders[HeldRaider];
    Raider.Root->SetActorLocation(Models[Target].Root->GetActorLocation() + FVector(0, 90, 0));
    Raider.StunnedUntil = MatchTime + 4.0f;
    DamageModel(Target);
    HeldRaider = INDEX_NONE;
    Status = TEXT("Direct hit! Throw again to save the runway.");
}

FString ARunwayRaidGameMode::GetStatusText() const
{
    const TCHAR* PhaseName = Phase == ERunwayRaidPhase::Show ? TEXT("THE SHOW")
        : Phase == ERunwayRaidPhase::Raid ? TEXT("RUNWAY RAID") : TEXT("THE MESS");
    const float Duration = Phase == ERunwayRaidPhase::Show ? ShowSeconds
        : Phase == ERunwayRaidPhase::Raid ? RaidSeconds : MessSeconds;
    const int32 Seconds = FMath::Max(0, FMath::CeilToInt(Duration - PhaseElapsed));
    return FString::Printf(TEXT("%s  %02d:%02d\nMODELS STANDING  %d / %d\nMODELS  %d  -  %d GOLDEN STATIC\n\n%s"),
        PhaseName, Seconds / 60, Seconds % 60, StandingModels(), Models.Num(), ModelWins, StaticWins, *Status);
}
