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

    public class MediaAiAnalysisDescriptionItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 智能描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 智能描述的可信度，取值范围是 0 到 100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// 智能描述标题
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Title")]
        public string Title{ get; set; }

        /// <summary>
        /// 智能描述关键词
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Keywords")]
        public string[] Keywords{ get; set; }

        /// <summary>
        /// 分段结果。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Paragraphs")]
        public AiParagraphInfo[] Paragraphs{ get; set; }

        /// <summary>
        /// 摘要思维导图地址
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MindMapUrl")]
        public string MindMapUrl{ get; set; }

        /// <summary>
        /// 摘要思维导图路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MindMapPath")]
        public string MindMapPath{ get; set; }

        /// <summary>
        /// 视频字幕文件路径。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitlePath")]
        public string SubtitlePath{ get; set; }

        /// <summary>
        /// 摘要文件存储位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamSimple(map, prefix + "Title", this.Title);
            this.SetParamArraySimple(map, prefix + "Keywords.", this.Keywords);
            this.SetParamArrayObj(map, prefix + "Paragraphs.", this.Paragraphs);
            this.SetParamSimple(map, prefix + "MindMapUrl", this.MindMapUrl);
            this.SetParamSimple(map, prefix + "MindMapPath", this.MindMapPath);
            this.SetParamSimple(map, prefix + "SubtitlePath", this.SubtitlePath);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
        }
    }
}

