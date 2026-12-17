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

    public class ModifyCloudNativeAPIGatewayLLMModelPriceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关实例Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>模型单价配置Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        [System.Obsolete]
        public ulong? Id{ get; set; }

        /// <summary>
        /// <p>模型单价配置UUID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelPriceId")]
        public string ModelPriceId{ get; set; }

        /// <summary>
        /// <p>模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InputPrice")]
        public string InputPrice{ get; set; }

        /// <summary>
        /// <p>模型输出单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OutputPrice")]
        public string OutputPrice{ get; set; }

        /// <summary>
        /// <p>单价类型支持 Fixed、Tiered、TimeBased，多模态计价仅支持 Fixed。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceType")]
        public string PriceType{ get; set; }

        /// <summary>
        /// <p>计价单位支持 Per1KTokens、Per1MTokens、PerSecond、PerMinute、Per1KCharacters、Per10KCharacters、PerImage、PerRequest、PerCredit（按积分），新格式的所有计费项共用目录 PriceUnits 中的一个单位。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnit")]
        public string PriceUnit{ get; set; }

        /// <summary>
        /// <p>货币单位，当前只支持CNY</p><p>枚举值：</p><ul><li>CNY： 人民币</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>模型命中缓存输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }

        /// <summary>
        /// <p>模型阶梯价配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tiers")]
        public AIGWLLMModelPriceTier[] Tiers{ get; set; }

        /// <summary>
        /// <p>模型供应商type</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>模型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// <p>自定义模型供应商名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderName")]
        public string CustomProviderName{ get; set; }

        /// <summary>
        /// <p>自定义供应商 ID。只有 provider- 前缀才绑定；不传或空串表示不绑定。其他取值忽略，不落库、不下发。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderId")]
        public string CustomProviderId{ get; set; }

        /// <summary>
        /// <p>额外信息列表</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public KeyValue[] ExtParams{ get; set; }

        /// <summary>
        /// <p>分时段计费单价配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimePeriods")]
        public AIGWModelPriceTimePeriodItem[] TimePeriods{ get; set; }

        /// <summary>
        /// <p>分时段计费为命中任一时段时的默认单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPrice")]
        public AIGWModelPriceDefaultPrice DefaultPrice{ get; set; }

        /// <summary>
        /// <p>已有多模态单价的模型场景，传入时须与原值一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>已有多模态单价绑定的目录 ID，传入时须与原值一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// <p>已有多模态单价绑定的目录版本，传入时须与原值一致。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogVersion")]
        public ulong? CatalogVersion{ get; set; }

        /// <summary>
        /// <p>传入时用 1 至 256 个目录计费项完整替换原列表，序列化后最多 65535 字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceItems")]
        public AIGWLLMModelPriceBillingItem[] PriceItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "ModelPriceId", this.ModelPriceId);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "PriceType", this.PriceType);
            this.SetParamSimple(map, prefix + "PriceUnit", this.PriceUnit);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
            this.SetParamArrayObj(map, prefix + "Tiers.", this.Tiers);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "CustomProviderName", this.CustomProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderId", this.CustomProviderId);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamArrayObj(map, prefix + "TimePeriods.", this.TimePeriods);
            this.SetParamObj(map, prefix + "DefaultPrice.", this.DefaultPrice);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogVersion", this.CatalogVersion);
            this.SetParamArrayObj(map, prefix + "PriceItems.", this.PriceItems);
        }
    }
}

