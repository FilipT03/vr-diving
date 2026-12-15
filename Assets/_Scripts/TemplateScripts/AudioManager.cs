/*
 * Copyright (c) 2026 Vasilije Bursać. All rights reserved.
 *
 * Project: Mobile VR demo with Google Cardboard SDK
 * Course:  Virtual Reality Systems
 *          Faculty of Technical Sciences, University of Novi Sad
 *
 * This file is original code written by the author as teaching
 * material for the course above.
 *
 * Students enrolled in the course may use, modify and extend this
 * code for learning purposes and for completing their academic
 * assignments and projects. This notice must be retained in all
 * copies and modified versions.
 *
 * Republishing or redistributing this code, in original or modified
 * form, as standalone educational material, tutorials or teaching
 * resources is not permitted without prior explicit written
 * permission from the author. Presenting the original implementation
 * as one's own work is not permitted.
 *
 * Third-party components (e.g. the Google Cardboard SDK) are not
 * covered by this notice and remain subject to their respective
 * authorship, copyright and licensing terms.
 * 
 * For permission requests or to report misuse, contact:
 * vasilijebursac@uns.ac.rs
 */

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.VisualScripting.Member;

namespace TemplateScripts
{
    public class AudioManager : PersistentSingleton<AudioManager>
    {
        [SerializeField] private List<AudioSource> musicAudioSources;
        [SerializeField] private List<AudioSource> effectsAudioSources;

        private List<float> musicVolumeOverrides;
        private List<float> effectsVolumeOverrides;

        [HideInInspector] public float musicVolume, effectsVolume;

        protected override void Awake()
        {
            base.Awake();
            musicVolumeOverrides = new List<float>();
            foreach (AudioSource source in musicAudioSources)
                musicVolumeOverrides.Add(source.volume);
            effectsVolumeOverrides = new List<float>();
            foreach (AudioSource source in effectsAudioSources)
                effectsVolumeOverrides.Add(source.volume);
        }

        public void PlaySound(AudioClip audioClip)
        {
            effectsAudioSources[0].PlayOneShot(audioClip);
        }

        public void PlaySound(AudioClip audioClip, float pitchMin, float pitchMax)
        {
            float oldPitch = effectsAudioSources[0].pitch;
            effectsAudioSources[0].pitch = Random.Range(pitchMin, pitchMax);
            effectsAudioSources[0].PlayOneShot(audioClip);
            effectsAudioSources[0].pitch = oldPitch;
        }

        public void PlaySound(AudioClip audioClip, float volume)
        {
            effectsAudioSources[0].PlayOneShot(audioClip, volume);
        }

        public void PlayRandomSound(AudioClip[] audioClips)
        {
            int randomAudioClipIndex = Random.Range(0, audioClips.Length);
            AudioClip audioClip = audioClips[randomAudioClipIndex];
            effectsAudioSources[0].PlayOneShot(audioClip);
        }

        public void PlayRandomSound(AudioClip[] audioClips, float volume)
        {
            int randomAudioClipIndex = Random.Range(0, audioClips.Length);
            AudioClip audioClip = audioClips[randomAudioClipIndex];
            effectsAudioSources[0].PlayOneShot(audioClip, volume);
        }

        public void PlayMusic(AudioClip audioClip, float volume, int index)
        {
            if (musicAudioSources[index].clip == audioClip)
                return;

            musicAudioSources[index].Stop();
            musicAudioSources[index].clip = audioClip;
            musicAudioSources[index].volume = volume;
            musicAudioSources[index].Play();
        }

        public void PauseMusic(int index)
        {
            musicAudioSources[index].Pause();
        }

        public void StopMusic(int index)
        {
            musicAudioSources[index].Stop();
        }

        public void ToggleMusic()
        {
            foreach (var source in musicAudioSources)
                source.mute = !source.mute;
        }

        public void ToggleMusic(bool state)
        {
            foreach (var source in musicAudioSources)
                source.mute = !state;
        }

        public void ToggleEffects()
        {
            foreach (var source in effectsAudioSources)
                source.mute = !source.mute;
        }

        public void ToggleEffects(bool state)
        {
            foreach (var source in effectsAudioSources)
                source.mute = !state;
        }

        public void ChangeMasterVolume(float volume)
        {
            AudioListener.volume = volume;
        }

        public void ChangeMusicVolume(float volume)
        {
            int i = 0;
            foreach (var source in musicAudioSources)
                source.volume = volume * musicVolumeOverrides[i++];
            musicVolume = volume;
        }

        public void ChangeEffectsVolume(float volume)
        {
            int i = 0;
            foreach (var source in effectsAudioSources)
                source.volume = volume * effectsVolumeOverrides[i++];
            effectsVolume = volume;
        }

        public float CalculateVolumeByCollisionForce(float collisionForce, float forceThreshold)
        {
            float volume = 1;

            if (collisionForce <= forceThreshold)
            {
                volume = collisionForce / forceThreshold;
            }

            Debug.Log("Volume: " + volume);

            return volume;
        }
    }
}