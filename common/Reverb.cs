// Human-created

namespace vaudioswapper;

public class Reverb
{
    public bool isManaged => native == null;
    public vaudionativewrapper.managed.Reverb native;
    public vaudio.Reverb managed;

    public bool Exists => isManaged ? (managed != null) : (native != null);

    /// <summary>Delay before early reflections are heard, in seconds (0–0.3)</summary>
    public float ReflectionsDelay => isManaged ? managed.ReflectionsDelay : native.ReflectionsDelay;

    /// <summary>Modal density of the late reverberation (0–1)</summary>
    public float Density => isManaged ? managed.Density : native.Density;

    /// <summary>Echo diffusion of the late reverberation (0–1)</summary>
    public float Diffusion => isManaged ? managed.Diffusion : native.Diffusion;

    /// <summary>Low-frequency gain of the reverb (0–1)</summary>
    public float GainLF => isManaged ? managed.GainLF : native.GainLF;

    /// <summary>High-frequency gain of the reverb (0–1)</summary>
    public float GainHF => isManaged ? managed.GainHF : native.GainHF;

    /// <summary>Overall linear gain of the reverb (0–1)</summary>
    public float Gain => isManaged ? managed.Gain : native.Gain;

    /// <summary>Reverberation decay time at mid frequencies, in seconds (0.1–20)</summary>
    public float DecayTime => isManaged ? managed.DecayTime : native.DecayTime;

    /// <summary>Ratio of low-frequency decay time to mid-frequency decay time (0.1–2)</summary>
    public float DecayLFRatio => isManaged ? managed.DecayLFRatio : native.DecayLFRatio;

    /// <summary>Ratio of high-frequency decay time to mid-frequency decay time (0.1–2)</summary>
    public float DecayHFRatio => isManaged ? managed.DecayHFRatio : native.DecayHFRatio;

    /// <summary>Linear gain of early reflections (0–3.16)</summary>
    public float ReflectionsGain => isManaged ? managed.ReflectionsGain : native.ReflectionsGain;

    /// <summary>Linear gain of late reverberation (0–10)</summary>
    public float LateReverbGain => isManaged ? managed.LateReverbGain : native.LateReverbGain;

    /// <summary>Delay of late reverberation relative to early reflections, in seconds (0–0.1)</summary>
    public float LateReverbDelay => isManaged ? managed.LateReverbDelay : native.LateReverbDelay;

    /// <summary>Cycling time of the echo effect, in seconds (0.075–0.25)</summary>
    public float EchoTime => isManaged ? managed.EchoTime : native.EchoTime;

    /// <summary>Amplitude of the echo effect (0–1)</summary>
    public float EchoDepth => isManaged ? managed.EchoDepth : native.EchoDepth;

    /// <summary>Cycling time of the modulation effect, in seconds (0.04–4)</summary>
    public float ModulationTime => isManaged ? managed.ModulationTime : native.ModulationTime;

    /// <summary>Amplitude of the modulation effect (0–1)</summary>
    public float ModulationDepth => isManaged ? managed.ModulationDepth : native.ModulationDepth;

    /// <summary>Linear gain applied per meter of distance for high-frequency air absorption (0.892–1)</summary>
    public float AirAbsorptionGainHF => isManaged ? managed.AirAbsorptionGainHF : native.AirAbsorptionGainHF;

    /// <summary>Reference frequency for high-frequency decay ratio, in Hz (1000–20000)</summary>
    public float HFReference => isManaged ? managed.HFReference : native.HFReference;

    /// <summary>Reference frequency for low-frequency decay ratio, in Hz (20–1000)</summary>
    public float LFReference => isManaged ? managed.LFReference : native.LFReference;

    /// <summary>Rolloff factor for reflected sound sources (0–10)</summary>
    public float RoomRolloffFactor => isManaged ? managed.RoomRolloffFactor : native.RoomRolloffFactor;

    /// <summary>Whether to limit high-frequency decay time to the air absorption limit (0 or 1)</summary>
    public int DecayHFLimit => isManaged ? managed.DecayHFLimit : native.DecayHFLimit;

    /// <summary>Cutoff frequency of a low-pass filter on the reverb, in Hz (20–20000). Matches FMOD's DSP_SFXREVERB.HIGHCUT</summary>
    public float HighCut => isManaged ? managed.HighCut : native.HighCut;

    /// <summary>Gain of a low-shelf filter on the reverb at LFReference, in decibels (-36–12). Matches FMOD's DSP_SFXREVERB.LOWSHELFGAIN</summary>
    public float LowShelfGain => isManaged ? managed.LowShelfGain : native.LowShelfGain;

    /// <summary>Level of the reverb signal, in decibels (-80–20). HighCut and LowShelfGain only cut from it. Matches FMOD's DSP_SFXREVERB.WETLEVEL</summary>
    public float WetLevel => isManaged ? managed.WetLevel : native.WetLevel;

    /// <summary>Blend of late reverb to early reflections, from 0 to 1. 0 is only early reflections, 1 is only late reverb. FMOD's DSP_SFXREVERB.EARLYLATEMIX takes it as a percent, so multiply by 100</summary>
    public float EarlyLateMix => isManaged ? managed.EarlyLateMix : native.EarlyLateMix;

    /// <summary>The percentage of energy that returned back to the emitter.</summary>
    public float ReturnedPercent => isManaged ? managed.ReturnedPercent : native.ReturnedPercent;
    /// <summary>The percentage of ambient occlusion energy that reached the edge of the world.</summary>
    public float OutsidePercent => isManaged ? managed.OutsidePercent : native.OutsidePercent;

    /// <summary>The low-frequency decay time in seconds.</summary>
    public float DecayTimeLF => isManaged ? managed.DecayTimeLF : native.DecayTimeLF;
    /// <summary>The high-frequency decay time in seconds.</summary>
    public float DecayTimeHF => isManaged ? managed.DecayTimeHF : native.DecayTimeHF;

    /// <summary>The average roughness/scattering of all surfaces that all rays hit.</summary>
    public float MaterialRoughness => isManaged ? managed.MaterialRoughness : native.MaterialRoughness;
    /// <summary>The average low-frequency absorption of all surfaces that all rays hit.</summary>
    public float MaterialAbsorptionLF => isManaged ? managed.MaterialAbsorptionLF : native.MaterialAbsorptionLF;
    /// <summary>The average high-frequency absorption of all surfaces that all rays hit.</summary>
    public float MaterialAbsorptionHF => isManaged ? managed.MaterialAbsorptionHF : native.MaterialAbsorptionHF;
    /// <summary>The average absorption of all surfaces that all rays hit.</summary>
    public float MaterialAbsorption => isManaged ? managed.MaterialAbsorption : native.MaterialAbsorption;

    public vaudio.Vector? GetRelativeDirection(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativeDirection(emitter.managed);
        else
            return ToDotnet(native.GetRelativeDirection(emitter.native));
    }

    public vaudio.Vector? GetRelativePortalDirection(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativePortalDirection(emitter.managed);
        else
            throw new NotSupportedException("GetRelativePortalDirection is not in the C SDK yet");
    }

    public vaudio.Vector? GetRelativePortalPosition(Emitter emitter, vaudio.Vector sourcePosition)
    {
        if (isManaged)
            return managed.GetRelativePortalPosition(emitter.managed, sourcePosition);
        else
            throw new NotSupportedException("GetRelativePortalPosition is not in the C SDK yet");
    }

    public vaudio.Vector? GetRelativeDirectDirection(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativeDirectDirection(emitter.managed);
        else
            throw new NotSupportedException("GetRelativeDirectDirection is not in the C SDK yet");
    }

    public bool GetRelativeGains(Emitter emitter, out float gainLF, out float gainHF)
    {
        if (isManaged)
        {
            gainLF = managed.GetRelativeGainLF(emitter.managed);
            gainHF = managed.GetRelativeGainHF(emitter.managed);
            return true;
        }
        else
            return native.GetRelativeGains(emitter.native, out gainLF, out gainHF);
    }

    public float? GetRelativeGainLF(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativeGainLF(emitter.managed);
        else
            return native.GetRelativeGains(emitter.native, out var gainLF, out _) ? gainLF : null;
    }

    public float? GetRelativeGainHF(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativeGainHF(emitter.managed);
        else
            return native.GetRelativeGains(emitter.native, out _, out var gainHF) ? gainHF : null;
    }

    /// <summary>Get reverb properties relative to the provided emitter</summary>
    public vaudio.RelativeReverb GetRelativeReverb(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativeReverb(emitter.managed);
        else
            throw new NotSupportedException("GetRelativeReverb is not in the C SDK yet");
    }

    /// <summary>How much of the reverb's low-frequency energy reaches the emitter through the portal</summary>
    public float? GetRelativePortalGainLF(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativePortalGainLF(emitter.managed);
        else
            throw new NotSupportedException("GetRelativePortalGainLF is not in the C SDK yet");
    }

    /// <summary>How much of the reverb's high-frequency energy reaches the emitter through the portal</summary>
    public float? GetRelativePortalGainHF(Emitter emitter)
    {
        if (isManaged)
            return managed.GetRelativePortalGainHF(emitter.managed);
        else
            throw new NotSupportedException("GetRelativePortalGainHF is not in the C SDK yet");
    }
}
