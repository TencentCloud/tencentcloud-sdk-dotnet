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

namespace TencentCloud.Cngw.V20230418.Models
{
    using System.Collections.Generic;

    public class AIGWLLMModelPriceListResult : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>模型单价配置列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DataList")]
        public AIGWLLMModelPrice[] DataList{ get; set; }

        /// <summary>
        /// <p>当前筛选条件下分页前的供应商列表，按供应商类型升序。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProviderList")]
        public AIGWLLMModelPriceProvider[] ProviderList{ get; set; }

        /// <summary>
        /// <p>记录总数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalCount")]
        public long? TotalCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "DataList.", this.DataList);
            this.SetParamArrayObj(map, prefix + "ProviderList.", this.ProviderList);
            this.SetParamSimple(map, prefix + "TotalCount", this.TotalCount);
        }
    }
}

