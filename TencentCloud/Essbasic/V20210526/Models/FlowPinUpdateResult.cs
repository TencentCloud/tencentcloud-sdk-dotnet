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

namespace TencentCloud.Essbasic.V20210526.Models
{
    using System.Collections.Generic;

    public class FlowPinUpdateResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>合同ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FlowId")]
        public string FlowId{ get; set; }

        /// <summary>
        /// <p>此合同下签署人PinCode更新汇总结果状态</p><p>枚举值：</p><ul><li>0： 全部成功</li><li>1： 部分成功 </li><li>2： 全部失败</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResultStatus")]
        public long? ResultStatus{ get; set; }

        /// <summary>
        /// <p>此合同下所有签署人PinCode更新的具体结果</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApproverResults")]
        public ApproverPinUpdateResult[] ApproverResults{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "FlowId", this.FlowId);
            this.SetParamSimple(map, prefix + "ResultStatus", this.ResultStatus);
            this.SetParamArrayObj(map, prefix + "ApproverResults.", this.ApproverResults);
        }
    }
}

