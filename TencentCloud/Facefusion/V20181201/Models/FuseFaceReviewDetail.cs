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

namespace TencentCloud.Facefusion.V20181201.Models
{
    using System.Collections.Generic;

    public class FuseFaceReviewDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 保留字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Field")]
        public string Field{ get; set; }

        /// <summary>
        /// 人员名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Label")]
        public string Label{ get; set; }

        /// <summary>
        /// 对应识别label的置信度，分数越高意味违法违规可能性越大。 
        /// 0到70，Suggestion建议为PASS； 
        /// 70到80，Suggestion建议为REVIEW； 
        /// 80到100，Suggestion建议为BLOCK。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Confidence")]
        public float? Confidence{ get; set; }

        /// <summary>
        /// 识别场景的审核结论：  
        /// PASS：正常 
        /// REVIEW：疑似  
        /// BLOCK：违规
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Field", this.Field);
            this.SetParamSimple(map, prefix + "Label", this.Label);
            this.SetParamSimple(map, prefix + "Confidence", this.Confidence);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
        }
    }
}

