/*
 * Copyright (c) 2018-2025 Tencent. All Rights Reserved.
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *     http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied.  See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */

namespace TencentCloud.Live.V20180801.Models
{
    using System.Collections.Generic;

    public class CreateLiveTranscodeTemplateRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板名称，例： 900p 仅支持字母和数字的组合。<br>长度限制：<br>  标准转码：1-10个字符<br>  极速高清转码：3-10个字符</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>视频码率。范围：0kbps - 8000kbps。<br>0为保持原始码率。<br>注: 转码模板有码率唯一要求，最终保存的码率可能与输入码率有所差别。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoBitrate")]
        public long? VideoBitrate{ get; set; }

        /// <summary>
        /// <p>音频编码。默认为自动适配</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Acodec")]
        public string Acodec{ get; set; }

        /// <summary>
        /// <p>音频码率，默认0。<br>范围：0-500。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioBitrate")]
        public long? AudioBitrate{ get; set; }

        /// <summary>
        /// <p>视频编码：h264/h265/origin，默认origin。</p><p>origin: 保持原始编码格式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Vcodec")]
        public string Vcodec{ get; set; }

        /// <summary>
        /// <p>模板描述。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>是否保留视频，0：否，1：是。默认1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedVideo")]
        public long? NeedVideo{ get; set; }

        /// <summary>
        /// <p>宽，默认0。<br>范围[0-3000]<br>数值必须是2的倍数，0是原始宽度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Width")]
        public long? Width{ get; set; }

        /// <summary>
        /// <p>是否保留音频，0：否，1：是。默认1。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeedAudio")]
        public long? NeedAudio{ get; set; }

        /// <summary>
        /// <p>高，默认0。<br>范围[0-3000]<br>数值必须是2的倍数，0是原始高度。<br>极速高清模板（AiTransCode = 1 的时候）必须传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Height")]
        public long? Height{ get; set; }

        /// <summary>
        /// <p>帧率，默认0。<br>范围0-60fps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Fps")]
        public long? Fps{ get; set; }

        /// <summary>
        /// <p>关键帧间隔，单位：秒。<br>默认原始的间隔<br>范围1-6</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Gop")]
        public long? Gop{ get; set; }

        /// <summary>
        /// <p>旋转角度，默认0。<br>可取值：0，90，180，270</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Rotate")]
        public long? Rotate{ get; set; }

        /// <summary>
        /// <p>编码质量：<br>baseline/main/high。默认baseline</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Profile")]
        public string Profile{ get; set; }

        /// <summary>
        /// <p>当设置的码率&gt;原始码率时，是否以原始码率为准。<br>0：否， 1：是<br>默认 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BitrateToOrig")]
        public long? BitrateToOrig{ get; set; }

        /// <summary>
        /// <p>当设置的高度&gt;原始高度时，是否以原始高度为准。<br>0：否， 1：是<br>默认 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HeightToOrig")]
        public long? HeightToOrig{ get; set; }

        /// <summary>
        /// <p>当设置的帧率&gt;原始帧率时，是否以原始帧率为准。<br>0：否， 1：是<br>默认 0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FpsToOrig")]
        public long? FpsToOrig{ get; set; }

        /// <summary>
        /// <p>是否是极速高清模板，0：否，1：是。默认0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AiTransCode")]
        public long? AiTransCode{ get; set; }

        /// <summary>
        /// <p>极速高清视频码率压缩比。<br>极速高清目标码率=VideoBitrate * (1-AdaptBitratePercent)</p><p>取值范围：0.0 到 0.5<br>智能降码：0.5 到 0.9。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdaptBitratePercent")]
        public float? AdaptBitratePercent{ get; set; }

        /// <summary>
        /// <p>是否以短边作为高度，0：否，1：是。默认0。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShortEdgeAsHeight")]
        public long? ShortEdgeAsHeight{ get; set; }

        /// <summary>
        /// <p>DRM 加密类型，可选值：fairplay、normalaes、widevine。<br>不传递或者为空字符串，清空之前的DRM配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMType")]
        public string DRMType{ get; set; }

        /// <summary>
        /// <p>DRM 加密项，可选值：AUDIO、SD、HD、UHD1、UHD2，后四个为一组，同组中的内容只能选一个。<br>不传递或者为空字符串，清空之前的DRM配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DRMTracks")]
        public string DRMTracks{ get; set; }

        /// <summary>
        /// <p>是否创建自适应码率，默认值 0。<br>0：否。<br>1：是。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAdaptiveBitRate")]
        public long? IsAdaptiveBitRate{ get; set; }

        /// <summary>
        /// <p>自适应码率，子转码模板信息，当 IsAdaptiveBitRate 为 1 时有效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdaptiveChildren")]
        public ChildTemplateInfo[] AdaptiveChildren{ get; set; }

        /// <summary>
        /// <p>HLS 分片类型。<br>可选值：ts、fmp4、空字符串。<br>注：编码方式为 H.265 时生效；非 H.265 时可将该字段设置为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsContainerFormat")]
        public string HlsContainerFormat{ get; set; }

        /// <summary>
        /// <p>编码标签。<br>可选值：hvc1、hev1、空字符串。<br>注：HLS 分片类型选择 fmp4 时生效；非 fmp4 时可将该字段设置为空字符串。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HlsMp4VideoCodecTag")]
        public string HlsMp4VideoCodecTag{ get; set; }

        /// <summary>
        /// <p>人脸模糊功能。<br>0 或不传：关闭。<br>1：开启。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OpenFaceBlur")]
        public long? OpenFaceBlur{ get; set; }

        /// <summary>
        /// <p>响度。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Loudness")]
        public float? Loudness{ get; set; }

        /// <summary>
        /// <p>直播字幕模板 Id 。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleTemplateId")]
        public long? SubtitleTemplateId{ get; set; }

        /// <summary>
        /// <p>是否智能降码，1 表示智能降码。如果设置了智能降码，AiTransCode  = 1、Height = 0、VideoBitrate = 0、AdaptBitratePercent、AudienceThreshold 必须传递。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudienceDrivenTranscode")]
        public long? AudienceDrivenTranscode{ get; set; }

        /// <summary>
        /// <p>智能降码人数阈值，当 AudienceDrivenTranscode = 1 时需要传递。</p><p>取值范围：[100, 1000000]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudienceThreshold")]
        public long? AudienceThreshold{ get; set; }

        /// <summary>
        /// <p>音频采样率，控制音频采样频率</p><p>单位：Hz</p><p>仅支持枚举值 44100、48000，0表示不配置该项</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioSampleRate")]
        public long? AudioSampleRate{ get; set; }

        /// <summary>
        /// <p>音频声道数</p><p>单位：路</p><p>1=单声道，2=双声道</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioChannels")]
        public long? AudioChannels{ get; set; }

        /// <summary>
        /// <p>是否透传 SEI 信息    </p><p>0=否，1=是</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PassthroughSEI")]
        public long? PassthroughSEI{ get; set; }

        /// <summary>
        /// <p>无人观看时停止时长阈值</p><p>单位：秒</p><p>取之范围为15 ~ 86400，0表示不配置该项；只支持普通转码跟极速高清模版  自适应码率模版不支持转码停止时长。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdleStopTime")]
        public long? IdleStopTime{ get; set; }

        /// <summary>
        /// <p>视频码率上限</p><p>取值范围：[101, 2000]</p><p>单位：kbps</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxVideoBitrate")]
        public long? MaxVideoBitrate{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "VideoBitrate", this.VideoBitrate);
            this.SetParamSimple(map, prefix + "Acodec", this.Acodec);
            this.SetParamSimple(map, prefix + "AudioBitrate", this.AudioBitrate);
            this.SetParamSimple(map, prefix + "Vcodec", this.Vcodec);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "NeedVideo", this.NeedVideo);
            this.SetParamSimple(map, prefix + "Width", this.Width);
            this.SetParamSimple(map, prefix + "NeedAudio", this.NeedAudio);
            this.SetParamSimple(map, prefix + "Height", this.Height);
            this.SetParamSimple(map, prefix + "Fps", this.Fps);
            this.SetParamSimple(map, prefix + "Gop", this.Gop);
            this.SetParamSimple(map, prefix + "Rotate", this.Rotate);
            this.SetParamSimple(map, prefix + "Profile", this.Profile);
            this.SetParamSimple(map, prefix + "BitrateToOrig", this.BitrateToOrig);
            this.SetParamSimple(map, prefix + "HeightToOrig", this.HeightToOrig);
            this.SetParamSimple(map, prefix + "FpsToOrig", this.FpsToOrig);
            this.SetParamSimple(map, prefix + "AiTransCode", this.AiTransCode);
            this.SetParamSimple(map, prefix + "AdaptBitratePercent", this.AdaptBitratePercent);
            this.SetParamSimple(map, prefix + "ShortEdgeAsHeight", this.ShortEdgeAsHeight);
            this.SetParamSimple(map, prefix + "DRMType", this.DRMType);
            this.SetParamSimple(map, prefix + "DRMTracks", this.DRMTracks);
            this.SetParamSimple(map, prefix + "IsAdaptiveBitRate", this.IsAdaptiveBitRate);
            this.SetParamArrayObj(map, prefix + "AdaptiveChildren.", this.AdaptiveChildren);
            this.SetParamSimple(map, prefix + "HlsContainerFormat", this.HlsContainerFormat);
            this.SetParamSimple(map, prefix + "HlsMp4VideoCodecTag", this.HlsMp4VideoCodecTag);
            this.SetParamSimple(map, prefix + "OpenFaceBlur", this.OpenFaceBlur);
            this.SetParamSimple(map, prefix + "Loudness", this.Loudness);
            this.SetParamSimple(map, prefix + "SubtitleTemplateId", this.SubtitleTemplateId);
            this.SetParamSimple(map, prefix + "AudienceDrivenTranscode", this.AudienceDrivenTranscode);
            this.SetParamSimple(map, prefix + "AudienceThreshold", this.AudienceThreshold);
            this.SetParamSimple(map, prefix + "AudioSampleRate", this.AudioSampleRate);
            this.SetParamSimple(map, prefix + "AudioChannels", this.AudioChannels);
            this.SetParamSimple(map, prefix + "PassthroughSEI", this.PassthroughSEI);
            this.SetParamSimple(map, prefix + "IdleStopTime", this.IdleStopTime);
            this.SetParamSimple(map, prefix + "MaxVideoBitrate", this.MaxVideoBitrate);
        }
    }
}

