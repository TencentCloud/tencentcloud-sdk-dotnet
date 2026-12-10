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

    public class SubtitleTemplate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模板 ID 。 CreateSubtitleTemplate 时，此参数不传。<br>ModifySubtitleTemplate 时，此参数必传。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateId")]
        public long? TemplateId{ get; set; }

        /// <summary>
        /// <p>模板名称。 CreateSubtitleTemplate 必填。前缀必须为subtitle ，名称总长度为9-38字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TemplateName")]
        public string TemplateName{ get; set; }

        /// <summary>
        /// <p>字幕描述信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// <p>字体。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Font")]
        public string Font{ get; set; }

        /// <summary>
        /// <p>字体颜色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FontColor")]
        public string FontColor{ get; set; }

        /// <summary>
        /// <p>是否展示背景框。0：不展示；3：展示。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayBackgroundBox")]
        public long? DisplayBackgroundBox{ get; set; }

        /// <summary>
        /// <p>水平距离。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("XPositionPercent")]
        public long? XPositionPercent{ get; set; }

        /// <summary>
        /// <p>垂直距离。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("YPositionPercent")]
        public long? YPositionPercent{ get; set; }

        /// <summary>
        /// <p>最大显示行数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxLines")]
        public long? MaxLines{ get; set; }

        /// <summary>
        /// <p>每行最大字数。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxWordsPerLine")]
        public long? MaxWordsPerLine{ get; set; }

        /// <summary>
        /// <p>预览内容。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewContent")]
        public string PreviewContent{ get; set; }

        /// <summary>
        /// <p>预览窗口宽。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewWindowWidth")]
        public long? PreviewWindowWidth{ get; set; }

        /// <summary>
        /// <p>预览窗口高。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PreviewWindowHeight")]
        public long? PreviewWindowHeight{ get; set; }

        /// <summary>
        /// <p>背景框颜色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundBoxColor")]
        public long? BackgroundBoxColor{ get; set; }

        /// <summary>
        /// <p>背景框不透明度：0表示完全透明，100表示完全不透明。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundBoxAlpha")]
        public long? BackgroundBoxAlpha{ get; set; }

        /// <summary>
        /// <p>音视频源的语言类型。<br>zh（中文）、en（英语）、ja（日语）、ko（韩语）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceLanguage")]
        public string SourceLanguage{ get; set; }

        /// <summary>
        /// <p>目标语言。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetLanguage")]
        public string[] TargetLanguage{ get; set; }

        /// <summary>
        /// <p>int</p><p>默认值：0</p><p>模式：0.字幕、1.字幕+同声传译。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// <p>翻译字幕字体。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateSubtitleFont")]
        public string TranslateSubtitleFont{ get; set; }

        /// <summary>
        /// <p>翻译字体的颜色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateSubtitleFontColor")]
        public long? TranslateSubtitleFontColor{ get; set; }

        /// <summary>
        /// <p>字幕展示效果。1:延时稳态展示; 2.实时动态展示。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayMode")]
        public long? DisplayMode{ get; set; }

        /// <summary>
        /// <p>字幕延迟展示时间,单位毫秒,只当display_mode为1时生效。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DelayTimeMS")]
        public long? DelayTimeMS{ get; set; }

        /// <summary>
        /// <p>热词 ID 。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HotWordsConfID")]
        public long? HotWordsConfID{ get; set; }

        /// <summary>
        /// <p>术语库id。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TermBaseConfID")]
        public long? TermBaseConfID{ get; set; }

        /// <summary>
        /// <p>字幕背景类型, 1:预置样式, 2:自定义上传。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundType")]
        public long? BackgroundType{ get; set; }

        /// <summary>
        /// <p>文本框的宽度占视频总宽度的百分比，范围是0-100。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextBoxWidthPercent")]
        public long? TextBoxWidthPercent{ get; set; }

        /// <summary>
        /// <p>背景图片的url，图片上传到cos后的地址。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroudPicURL")]
        public string BackgroudPicURL{ get; set; }

        /// <summary>
        /// <p>背景图片距 字幕内容最左侧的距离 占视频总宽度的百分比 范围是-10000-10000。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicXPositionPercent")]
        public long? BackgroundPicXPositionPercent{ get; set; }

        /// <summary>
        /// <p>背景图片距 字幕内容最左上角的距离 占视频总高度的百分比 范围是-10000-10000。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicYPositionPercent")]
        public long? BackgroundPicYPositionPercent{ get; set; }

        /// <summary>
        /// <p>背景图片的宽度占字幕总宽度的百分比，范围是0-10000。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicWidthPercent")]
        public long? BackgroundPicWidthPercent{ get; set; }

        /// <summary>
        /// <p>背景图片的高度占字幕总高度的百分比，范围是0-10000。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BackgroundPicHeightPercent")]
        public long? BackgroundPicHeightPercent{ get; set; }

        /// <summary>
        /// <p>文本框与左侧的距离占视频总宽度的百分比，范围是0-10000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextBoxXPositionPercent")]
        public long? TextBoxXPositionPercent{ get; set; }

        /// <summary>
        /// <p>文本框与底部的距离占视频总高度的百分比，范围是0-10000</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TextBoxYPositionPercent")]
        public long? TextBoxYPositionPercent{ get; set; }

        /// <summary>
        /// <p>实时声译音色id,具体值需要参考腾讯云语音合成(TTS)服务支持的音色id列表。1代表同声的音色。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTranslationVoiceType")]
        public long? AudioTranslationVoiceType{ get; set; }

        /// <summary>
        /// <p>绑定的审核模板id</p><p>默认值：0</p><p>默认为0，代表没有绑定审核模板</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AuditConfId")]
        public long? AuditConfId{ get; set; }

        /// <summary>
        /// <p>绑定的审核模板的biztype</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioTextBizType")]
        public string AudioTextBizType{ get; set; }

        /// <summary>
        /// <p>字幕模式</p><p>枚举值：</p><ul><li>hardsub： 压制字幕（硬字幕，默认）</li><li>softsub： 外挂字幕（HLS + WebVTT)</li></ul><p>默认值：hardsub</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mode")]
        public string Mode{ get; set; }

        /// <summary>
        /// <p>单语或双语选项</p><p>枚举值：</p><ul><li>mono： 单语字幕</li><li>dual： 双语字幕</li></ul><p>默认值：mono</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleLangType")]
        public string SubtitleLangType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "TemplateId", this.TemplateId);
            this.SetParamSimple(map, prefix + "TemplateName", this.TemplateName);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Font", this.Font);
            this.SetParamSimple(map, prefix + "FontColor", this.FontColor);
            this.SetParamSimple(map, prefix + "DisplayBackgroundBox", this.DisplayBackgroundBox);
            this.SetParamSimple(map, prefix + "XPositionPercent", this.XPositionPercent);
            this.SetParamSimple(map, prefix + "YPositionPercent", this.YPositionPercent);
            this.SetParamSimple(map, prefix + "MaxLines", this.MaxLines);
            this.SetParamSimple(map, prefix + "MaxWordsPerLine", this.MaxWordsPerLine);
            this.SetParamSimple(map, prefix + "PreviewContent", this.PreviewContent);
            this.SetParamSimple(map, prefix + "PreviewWindowWidth", this.PreviewWindowWidth);
            this.SetParamSimple(map, prefix + "PreviewWindowHeight", this.PreviewWindowHeight);
            this.SetParamSimple(map, prefix + "BackgroundBoxColor", this.BackgroundBoxColor);
            this.SetParamSimple(map, prefix + "BackgroundBoxAlpha", this.BackgroundBoxAlpha);
            this.SetParamSimple(map, prefix + "SourceLanguage", this.SourceLanguage);
            this.SetParamArraySimple(map, prefix + "TargetLanguage.", this.TargetLanguage);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "TranslateSubtitleFont", this.TranslateSubtitleFont);
            this.SetParamSimple(map, prefix + "TranslateSubtitleFontColor", this.TranslateSubtitleFontColor);
            this.SetParamSimple(map, prefix + "DisplayMode", this.DisplayMode);
            this.SetParamSimple(map, prefix + "DelayTimeMS", this.DelayTimeMS);
            this.SetParamSimple(map, prefix + "HotWordsConfID", this.HotWordsConfID);
            this.SetParamSimple(map, prefix + "TermBaseConfID", this.TermBaseConfID);
            this.SetParamSimple(map, prefix + "BackgroundType", this.BackgroundType);
            this.SetParamSimple(map, prefix + "TextBoxWidthPercent", this.TextBoxWidthPercent);
            this.SetParamSimple(map, prefix + "BackgroudPicURL", this.BackgroudPicURL);
            this.SetParamSimple(map, prefix + "BackgroundPicXPositionPercent", this.BackgroundPicXPositionPercent);
            this.SetParamSimple(map, prefix + "BackgroundPicYPositionPercent", this.BackgroundPicYPositionPercent);
            this.SetParamSimple(map, prefix + "BackgroundPicWidthPercent", this.BackgroundPicWidthPercent);
            this.SetParamSimple(map, prefix + "BackgroundPicHeightPercent", this.BackgroundPicHeightPercent);
            this.SetParamSimple(map, prefix + "TextBoxXPositionPercent", this.TextBoxXPositionPercent);
            this.SetParamSimple(map, prefix + "TextBoxYPositionPercent", this.TextBoxYPositionPercent);
            this.SetParamSimple(map, prefix + "AudioTranslationVoiceType", this.AudioTranslationVoiceType);
            this.SetParamSimple(map, prefix + "AuditConfId", this.AuditConfId);
            this.SetParamSimple(map, prefix + "AudioTextBizType", this.AudioTextBizType);
            this.SetParamSimple(map, prefix + "Mode", this.Mode);
            this.SetParamSimple(map, prefix + "SubtitleLangType", this.SubtitleLangType);
        }
    }
}

