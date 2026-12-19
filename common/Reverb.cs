// Human-created

namespace vaudioswapper;

public class Reverb
{
    public bool isManaged => native == null;
    public vaudionativewrapper.managed.Reverb native;
    public vaudio.Reverb managed;

    public bool Exists
    {
        get
        {
            if (isManaged)
                return managed != null;

            return native != null;
        }
    }

    /// <summary>Delay before early reflections are heard, in seconds (0–0.3)</summary>
    public float ReflectionsDelay
    {
        get
        {
            if (isManaged)
                return managed.ReflectionsDelay;
            else
                return native.ReflectionsDelay;
        }
    }

    /// <summary>Modal density of the late reverberation (0–1)</summary>
    public float Density
    {
        get
        {
            if (isManaged)
                return managed.Density;
            else
                return native.Density;
        }
    }

    /// <summary>Echo diffusion of the late reverberation (0–1)</summary>
    public float Diffusion
    {
        get
        {
            if (isManaged)
                return managed.Diffusion;
            else
                return native.Diffusion;
        }
    }

    /// <summary>Low-frequency gain of the reverb (0–1)</summary>
    public float GainLF
    {
        get
        {
            if (isManaged)
                return managed.GainLF;
            else
                return native.GainLF;
        }
    }

    /// <summary>High-frequency gain of the reverb (0–1)</summary>
    public float GainHF
    {
        get
        {
            if (isManaged)
                return managed.GainHF;
            else
                return native.GainHF;
        }
    }

    /// <summary>Overall linear gain of the reverb (0–1)</summary>
    public float Gain
    {
        get
        {
            if (isManaged)
                return managed.Gain;
            else
                return native.Gain;
        }
    }

    /// <summary>Reverberation decay time at mid frequencies, in seconds (0.1–20)</summary>
    public float DecayTime
    {
        get
        {
            if (isManaged)
                return managed.DecayTime;
            else
                return native.DecayTime;
        }
    }

    /// <summary>Ratio of low-frequency decay time to mid-frequency decay time (0.1–2)</summary>
    public float DecayLFRatio
    {
        get
        {
            if (isManaged)
                return managed.DecayLFRatio;
            else
                return native.DecayLFRatio;
        }
    }

    /// <summary>Ratio of high-frequency decay time to mid-frequency decay time (0.1–2)</summary>
    public float DecayHFRatio
    {
        get
        {
            if (isManaged)
                return managed.DecayHFRatio;
            else
                return native.DecayHFRatio;
        }
    }

    /// <summary>Linear gain of early reflections (0–3.16)</summary>
    public float ReflectionsGain
    {
        get
        {
            if (isManaged)
                return managed.ReflectionsGain;
            else
                return native.ReflectionsGain;
        }
    }

    /// <summary>Linear gain of late reverberation (0–10)</summary>
    public float LateReverbGain
    {
        get
        {
            if (isManaged)
                return managed.LateReverbGain;
            else
                return native.LateReverbGain;
        }
    }

    /// <summary>Delay of late reverberation relative to early reflections, in seconds (0–0.1)</summary>
    public float LateReverbDelay
    {
        get
        {
            if (isManaged)
                return managed.LateReverbDelay;
            else
                return native.LateReverbDelay;
        }
    }

    /// <summary>Cycling time of the echo effect, in seconds (0.075–0.25)</summary>
    public float EchoTime
    {
        get
        {
            if (isManaged)
                return managed.EchoTime;
            else
                return native.EchoTime;
        }
    }

    /// <summary>Amplitude of the echo effect (0–1)</summary>
    public float EchoDepth
    {
        get
        {
            if (isManaged)
                return managed.EchoDepth;
            else
                return native.EchoDepth;
        }
    }

    /// <summary>Cycling time of the modulation effect, in seconds (0.04–4)</summary>
    public float ModulationTime
    {
        get
        {
            if (isManaged)
                return managed.ModulationTime;
            else
                return native.ModulationTime;
        }
    }

    /// <summary>Amplitude of the modulation effect (0–1)</summary>
    public float ModulationDepth
    {
        get
        {
            if (isManaged)
                return managed.ModulationDepth;
            else
                return native.ModulationDepth;
        }
    }

    /// <summary>Linear gain applied per meter of distance for high-frequency air absorption (0.892–1)</summary>
    public float AirAbsorptionGainHF
    {
        get
        {
            if (isManaged)
                return managed.AirAbsorptionGainHF;
            else
                return native.AirAbsorptionGainHF;
        }
    }

    /// <summary>Reference frequency for high-frequency decay ratio, in Hz (1000–20000)</summary>
    public float HFReference
    {
        get
        {
            if (isManaged)
                return managed.HFReference;
            else
                return native.HFReference;
        }
    }

    /// <summary>Reference frequency for low-frequency decay ratio, in Hz (20–1000)</summary>
    public float LFReference
    {
        get
        {
            if (isManaged)
                return managed.LFReference;
            else
                return native.LFReference;
        }
    }

    /// <summary>Rolloff factor for reflected sound sources (0–10)</summary>
    public float RoomRolloffFactor
    {
        get
        {
            if (isManaged)
                return managed.RoomRolloffFactor;
            else
                return native.RoomRolloffFactor;
        }
    }

    /// <summary>Whether to limit high-frequency decay time to the air absorption limit (0 or 1)</summary>
    public int DecayHFLimit
    {
        get
        {
            if (isManaged)
                return managed.DecayHFLimit;
            else
                return native.DecayHFLimit;
        }
    }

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
    /// <summary>
    /// The low-frequency reverberation decay time measured from the echogram.<br/>
    /// Calculated using RT20, RT30, or RT60 method depending on echogram length and room size.<br/>
    /// Used to calculate DecayTime and DecayLFRatio.
    /// </summary>
    public float DecayTimeLF => isManaged ? managed.DecayTimeLF : native.DecayTimeLF;
    /// <summary>
    /// The high-frequency reverberation decay time measured from the echogram.<br/>
    /// Calculated using RT20, RT30, or RT60 method depending on echogram length and room size.<br/>
    /// Used to calculate DecayTime and DecayHFRatio.
    /// </summary>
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
            return managed.HasRelativeResults(emitter.managed) ? managed.GetRelativeDirection(emitter.managed) : null;
        else
            return ToDotnet(native.GetRelativeDirection(emitter.native));
    }

    public vaudio.Vector? GetRelativeDirectionPortal(Emitter emitter)
    {
        if (isManaged)
            return managed.HasRelativeResults(emitter.managed) ? managed.GetRelativeDirectionPortal(emitter.managed) : null;
        else
            throw new NotSupportedException("GetRelativeDirectionPortal is not in the C SDK yet");
    }

    public vaudio.Vector? GetRelativeDirectionDirect(Emitter emitter)
    {
        if (isManaged)
            return managed.HasRelativeResults(emitter.managed) ? managed.GetRelativeDirectionDirect(emitter.managed) : null;
        else
            throw new NotSupportedException("GetRelativeDirectionDirect is not in the C SDK yet");
    }

    public bool GetRelativeGains(Emitter emitter, out float gainLF, out float gainHF)
    {
        gainLF = 0;
        gainHF = 0;

        if (isManaged)
        {
            if (!managed.HasRelativeResults(emitter.managed))
                return false;
            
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
            return managed.HasRelativeResults(emitter.managed) ? managed.GetRelativeGainLF(emitter.managed) : null;
        else
            return native.GetRelativeGains(emitter.native, out var gainLF, out _) ? gainLF : null;
    }

    public float? GetRelativeGainHF(Emitter emitter)
    {
        if (isManaged)
            return managed.HasRelativeResults(emitter.managed) ? managed.GetRelativeGainHF(emitter.managed) : null;
        else
            return native.GetRelativeGains(emitter.native, out _, out var gainHF) ? gainHF : null;
    }
}
