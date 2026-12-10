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

namespace TencentCloud.Adp.V20260520.Models
{
    using System.Collections.Generic;

    public class ModelUsageDetail : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>API Key 别名或脱敏值；禁止返回明文密钥</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ApiKeyDisplay")]
        public string ApiKeyDisplay{ get; set; }

        /// <summary>
        /// <p>计费方式；非模型 API 或历史数据可为未指定；后付费不产生 PU</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingType")]
        public long? BillingType{ get; set; }

        /// <summary>
        /// <p>调用类型，来源于计费 scene_billing（与 filter.call_type 对应）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CallType")]
        public string CallType{ get; set; }

        /// <summary>
        /// <p>本次调用消耗 PU 量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ConsumptionPU")]
        public float? ConsumptionPU{ get; set; }

        /// <summary>
        /// <p>是否默认知识库，仅ResourceType=5（知识库容量）业务下有意义</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsDefaultKB")]
        public bool? IsDefaultKB{ get; set; }

        /// <summary>
        /// <p>模型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>MODEL 域单次调用的消耗计量列表（权威字段）：按单位+label 分项列出每类计量。unit=TOKEN 时 label 区分 Token 子类别(input、output、avg、cache)，label 为空表示 total_tokens；unit=PAGE_COUNT 表示模型消耗页数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceConsumptionList")]
        public ResourceConsumption[] ResourceConsumptionList{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ApiKeyDisplay", this.ApiKeyDisplay);
            this.SetParamSimple(map, prefix + "BillingType", this.BillingType);
            this.SetParamSimple(map, prefix + "CallType", this.CallType);
            this.SetParamSimple(map, prefix + "ConsumptionPU", this.ConsumptionPU);
            this.SetParamSimple(map, prefix + "IsDefaultKB", this.IsDefaultKB);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamArrayObj(map, prefix + "ResourceConsumptionList.", this.ResourceConsumptionList);
        }
    }
}

