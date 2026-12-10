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

namespace TencentCloud.Vm.V20210922.Models
{
    using System.Collections.Generic;

    public class VideoLLMDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>命中的标签名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LabelName")]
        public string LabelName{ get; set; }

        /// <summary>
        /// <p>命中标签的原因</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Reason")]
        public string Reason{ get; set; }

        /// <summary>
        /// <p>命中的文本内容</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetText")]
        public string[] TargetText{ get; set; }

        /// <summary>
        /// <p>违规建议</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Suggestion")]
        public string Suggestion{ get; set; }

        /// <summary>
        /// <p>其他信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Extra")]
        public string Extra{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LabelName", this.LabelName);
            this.SetParamSimple(map, prefix + "Reason", this.Reason);
            this.SetParamArraySimple(map, prefix + "TargetText.", this.TargetText);
            this.SetParamSimple(map, prefix + "Suggestion", this.Suggestion);
            this.SetParamSimple(map, prefix + "Extra", this.Extra);
        }
    }
}

