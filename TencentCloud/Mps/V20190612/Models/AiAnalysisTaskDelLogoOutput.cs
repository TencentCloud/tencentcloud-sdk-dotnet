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

namespace TencentCloud.Mps.V20190612.Models
{
    using System.Collections.Generic;

    public class AiAnalysisTaskDelLogoOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>擦除后文件的路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>擦除后文件的存储位置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>基于画面提取的字幕文件路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginSubtitlePath")]
        public string OriginSubtitlePath{ get; set; }

        /// <summary>
        /// <p>基于画面提取的字幕翻译文件路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateSubtitlePath")]
        public string TranslateSubtitlePath{ get; set; }

        /// <summary>
        /// <p>擦除的字幕位置。<strong>注意</strong>：仅对字幕提取且开启返回字幕位置时有效。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitlePos")]
        public SubtitlePosition SubtitlePos{ get; set; }

        /// <summary>
        /// <p>音色克隆后的视频文件地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceClonedVideo")]
        public string VoiceClonedVideo{ get; set; }

        /// <summary>
        /// <p>音色克隆的标注文件地址</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VoiceClonedMarkFile")]
        public string VoiceClonedMarkFile{ get; set; }

        /// <summary>
        /// <p>仅做擦除的视频结果路径</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ErasedVideoPath")]
        public string ErasedVideoPath{ get; set; }

        /// <summary>
        /// <p>音色克隆编辑信息</p><p>用于音色克隆二次修改的编辑信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DubbingEditInfoUrl")]
        public string DubbingEditInfoUrl{ get; set; }

        /// <summary>
        /// <p>擦除后文件的FileId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FileId")]
        public string FileId{ get; set; }

        /// <summary>
        /// <p>基于画面提取的字幕文件FileId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OriginSubtitleFileId")]
        public string OriginSubtitleFileId{ get; set; }

        /// <summary>
        /// <p>基于画面提取的字幕翻译文件FileId    。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TranslateSubtitleFileId")]
        public string TranslateSubtitleFileId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "OriginSubtitlePath", this.OriginSubtitlePath);
            this.SetParamSimple(map, prefix + "TranslateSubtitlePath", this.TranslateSubtitlePath);
            this.SetParamObj(map, prefix + "SubtitlePos.", this.SubtitlePos);
            this.SetParamSimple(map, prefix + "VoiceClonedVideo", this.VoiceClonedVideo);
            this.SetParamSimple(map, prefix + "VoiceClonedMarkFile", this.VoiceClonedMarkFile);
            this.SetParamSimple(map, prefix + "ErasedVideoPath", this.ErasedVideoPath);
            this.SetParamSimple(map, prefix + "DubbingEditInfoUrl", this.DubbingEditInfoUrl);
            this.SetParamSimple(map, prefix + "FileId", this.FileId);
            this.SetParamSimple(map, prefix + "OriginSubtitleFileId", this.OriginSubtitleFileId);
            this.SetParamSimple(map, prefix + "TranslateSubtitleFileId", this.TranslateSubtitleFileId);
        }
    }
}

