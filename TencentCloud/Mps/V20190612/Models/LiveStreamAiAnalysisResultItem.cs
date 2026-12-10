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

    public class LiveStreamAiAnalysisResultItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 结果的类型，取值范围：
        /// <li>SegmentRecognition：拆条。</li>
        /// <li>Highlight ：集锦。</li>
        /// <li> Description：摘要。</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 拆条结果，当 Type 为
        /// SegmentRecognition 时有效。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SegmentResultSet")]
        public SegmentRecognitionItem[] SegmentResultSet{ get; set; }

        /// <summary>
        /// 集锦结果，当Type 为 Highlight 时有效。
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HighlightResultSet")]
        public MediaAiAnalysisHighlightItem[] HighlightResultSet{ get; set; }

        /// <summary>
        /// 摘要结果，当Type 为 Description 时有效。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DescriptionResult")]
        public LiveAiAnalysisDescriptionItem DescriptionResult{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamArrayObj(map, prefix + "SegmentResultSet.", this.SegmentResultSet);
            this.SetParamArrayObj(map, prefix + "HighlightResultSet.", this.HighlightResultSet);
            this.SetParamObj(map, prefix + "DescriptionResult.", this.DescriptionResult);
        }
    }
}

