// Human-created

namespace vaudioswapper;

internal unsafe class CustomReverbFormulasAdapter : vaudionativewrapper.managed.CustomReverbFormulas
{
    private readonly vaudio.CustomReverbFormulas inner;

    public CustomReverbFormulasAdapter(vaudio.CustomReverbFormulas inner)
    {
        this.inner = inner;
    }

    public override void Initialise(vaudionativewrapper.Reverb* reverb, float totalReturnedEnergyLF, float totalReturnedEnergyHF, float echogramGranularity, float[] echogramLF, float[] echogramHF, float[] echogramAverage)
    {
        // Copy every public field so custom formulas see the same Reverb in both SDKs. Relative results aren't copied
        var managedReverb = new vaudio.Reverb()
        {
            // EAX
            ReflectionsDelay = reverb->reflectionsDelay,
            Density = reverb->density,
            Diffusion = reverb->diffusion,
            GainLF = reverb->gainLF,
            GainHF = reverb->gainHF,
            Gain = reverb->gain,
            DecayTime = reverb->decayTime,
            DecayLFRatio = reverb->decayLFRatio,
            DecayHFRatio = reverb->decayHFRatio,
            ReflectionsGain = reverb->reflectionsGain,
            LateReverbGain = reverb->lateReverbGain,
            LateReverbDelay = reverb->lateReverbDelay,
            EchoTime = reverb->echoTime,
            EchoDepth = reverb->echoDepth,
            ModulationTime = reverb->modulationTime,
            ModulationDepth = reverb->modulationDepth,
            AirAbsorptionGainHF = reverb->airAbsorptionGainHF,
            HFReference = reverb->hfReference,
            LFReference = reverb->lfReference,
            RoomRolloffFactor = reverb->roomRolloffFactor,
            DecayHFLimit = reverb->decayHFLimit,

            // FMOD
            HighCut = reverb->highCut,
            LowShelfGain = reverb->lowShelfGain,
            WetLevel = reverb->wetLevel,
            EarlyLateMix = reverb->earlyLateMix,

            // Processed
            ReturnedPercent = reverb->returnedPercent,
            OutsidePercent = reverb->outsidePercent,
            DecayTimeLF = reverb->decayTimeLF,
            DecayTimeHF = reverb->decayTimeHF,
            MaterialRoughness = reverb->materialRoughness,
            MaterialAbsorptionLF = reverb->materialAbsorptionLF,
            MaterialAbsorptionHF = reverb->materialAbsorptionHF,
            MaterialAbsorption = reverb->materialAbsorption
        };

        inner.Initialise(managedReverb, totalReturnedEnergyLF, totalReturnedEnergyHF, echogramGranularity, echogramLF, echogramHF, echogramAverage);
    }

    public override float CalculateDiffusion() => inner.CalculateDiffusion();

    public override float CalculateDensity() => inner.CalculateDensity();

    public override float CalculateReflectionsDelay(float energyThreshold) => inner.CalculateReflectionsDelay(energyThreshold);

    public override float CalculateLateReverbDelay() => inner.CalculateLateReverbDelay();

    public override void CalculateFrequencyGains(float referenceEnergy, out float lfGain, out float hfGain) => inner.CalculateFrequencyGains(referenceEnergy, out lfGain, out hfGain);

    public override void CalculateReflectionsAndLateReverbGain(float earlyLateTransitionMs, float referenceEnergy, out float reflectionsGain, out float lateReverbGain) => inner.CalculateReflectionsAndLateReverbGain(earlyLateTransitionMs, referenceEnergy, out reflectionsGain, out lateReverbGain);

    public override float CalculateRT60(float[] echogram) => inner.CalculateRT60(echogram);

    public override float CalculateHighCut(float hfReference) => inner.CalculateHighCut(hfReference);

    public override float CalculateLowShelfGain() => inner.CalculateLowShelfGain();

    public override float CalculateWetLevel(float earlyLateTransitionMs, float referenceEnergy, float gain) => inner.CalculateWetLevel(earlyLateTransitionMs, referenceEnergy, gain);

    public override float CalculateEarlyLateMix(float earlyLateTransitionMs) => inner.CalculateEarlyLateMix(earlyLateTransitionMs);
}
