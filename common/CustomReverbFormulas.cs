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
        var managedProcessed = new vaudio.Reverb()
        {
            // TODO - this was old ProcessedReverb fields. copy anything else?
            ReturnedPercent = reverb->returnedPercent,
            OutsidePercent = reverb->outsidePercent,
            DecayTimeLF = reverb->decayTimeLF,
            DecayTimeHF = reverb->decayTimeHF,
            MaterialRoughness = reverb->materialRoughness,
            MaterialAbsorptionLF = reverb->materialAbsorptionLF,
            MaterialAbsorptionHF = reverb->materialAbsorptionHF
        };

        inner.Initialise(managedProcessed, totalReturnedEnergyLF, totalReturnedEnergyHF, echogramGranularity, echogramLF, echogramHF, echogramAverage);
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
