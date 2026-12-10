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

namespace TencentCloud.Faceid.V20180301.Models
{
    using System.Collections.Generic;

    public class DetectAIFakeFacesResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>对于输入图片/视频的检测结果，检测是否存在人脸攻击。</p><ul><li>Low：低攻击风险。</li><li>Mid：中度疑似攻击。</li><li>High：高度疑似攻击。</li></ul><p>建议返回值为High时判断为拦截，Mid和Low判断为通过，以更好平衡安全性和通过率。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackRiskLevel")]
        public string AttackRiskLevel{ get; set; }

        /// <summary>
        /// <p>检测到的疑似攻击痕迹列表，仅当AttackRiskLevel为High或Mid时返回。</p><ul><li>说明：未检测到攻击痕迹时，返回空数组。</li><li>此出参仅作为结果判断的参考，实际应用仍建议使用AttackRiskLevel的结果。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AttackRiskDetailList")]
        public AttackRiskDetail[] AttackRiskDetailList{ get; set; }

        /// <summary>
        /// <p>返回额外信息（包括命中模板的详细信息）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraInfo")]
        public ExtraInfo ExtraInfo{ get; set; }

        /// <summary>
        /// <p>附加风险结论的独立容器，回答“本次附加风险检查是否可信、有没有发现问题”。</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraRiskResult")]
        public ExtraRiskResult ExtraRiskResult{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AttackRiskLevel", this.AttackRiskLevel);
            this.SetParamArrayObj(map, prefix + "AttackRiskDetailList.", this.AttackRiskDetailList);
            this.SetParamObj(map, prefix + "ExtraInfo.", this.ExtraInfo);
            this.SetParamObj(map, prefix + "ExtraRiskResult.", this.ExtraRiskResult);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

