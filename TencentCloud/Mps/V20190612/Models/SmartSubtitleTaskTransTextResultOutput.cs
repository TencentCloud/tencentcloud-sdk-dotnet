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

    public class SmartSubtitleTaskTransTextResultOutput : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>翻译片段列表。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentSet")]
        public SmartSubtitleTaskTransTextSegmentItem[] SegmentSet{ get; set; }

        /// <summary>
        /// <p>字幕文件地址。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitlePath")]
        public string SubtitlePath{ get; set; }

        /// <summary>
        /// <p>智能字幕结果存储信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputStorage")]
        public TaskOutputStorage OutputStorage{ get; set; }

        /// <summary>
        /// <p>字幕文件路径。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Path")]
        public string Path{ get; set; }

        /// <summary>
        /// <p>多语言翻译时返回翻译结果。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitleResults")]
        public SubtitleTransResultItem[] SubtitleResults{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "SegmentSet.", this.SegmentSet);
            this.SetParamSimple(map, prefix + "SubtitlePath", this.SubtitlePath);
            this.SetParamObj(map, prefix + "OutputStorage.", this.OutputStorage);
            this.SetParamSimple(map, prefix + "Path", this.Path);
            this.SetParamArrayObj(map, prefix + "SubtitleResults.", this.SubtitleResults);
        }
    }
}

