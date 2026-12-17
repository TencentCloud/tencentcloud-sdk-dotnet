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

    public class CreateCloudNativeAPIGatewayLLMModelPriceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>网关实例Id</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GatewayId")]
        public string GatewayId{ get; set; }

        /// <summary>
        /// <p>模型提供商的Type类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// <p>模型名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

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
        /// <p>模型单价货币类型</p><p>枚举值：</p><ul><li>CNY： 人民币</li></ul><p>当前仅支持CNY</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Currency")]
        public string Currency{ get; set; }

        /// <summary>
        /// <p>自定义供应商名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderName")]
        public string CustomProviderName{ get; set; }

        /// <summary>
        /// <p>自定义供应商 ID。只有 provider- 前缀才绑定；不传或空串表示不绑定。其他取值忽略，不落库、不下发。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomProviderId")]
        public string CustomProviderId{ get; set; }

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
        /// <p>缓存命中模型输入单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CachedInputPrice")]
        public string CachedInputPrice{ get; set; }

        /// <summary>
        /// <p>模型阶梯价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tiers")]
        public AIGWLLMModelPriceTier[] Tiers{ get; set; }

        /// <summary>
        /// <p>分时段计价配置</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimePeriods")]
        public AIGWModelPriceTimePeriodItem[] TimePeriods{ get; set; }

        /// <summary>
        /// <p>分时段计价未命中任意时间段时的默认单价</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DefaultPrice")]
        public AIGWModelPriceDefaultPrice DefaultPrice{ get; set; }

        /// <summary>
        /// <p>额外参数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtParams")]
        public KeyValue[] ExtParams{ get; set; }

        /// <summary>
        /// <p>模型场景支持 Chat、Embedding、Rerank、Video、ASR、TTS、Image，多模态创建时使用目录返回的场景。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// <p>目录接口返回的稳定ID；新ID为32位无连字符UUID，兼容历史ID，上限64字符。多模态创建必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// <p>启用中的目录版本，多模态创建时必填。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogVersion")]
        public ulong? CatalogVersion{ get; set; }

        /// <summary>
        /// <p>多模态创建时填写 1 至 256 个目录计费项及单价，序列化后最多 65535 字节。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceItems")]
        public AIGWLLMModelPriceBillingItem[] PriceItems{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "GatewayId", this.GatewayId);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "PriceType", this.PriceType);
            this.SetParamSimple(map, prefix + "PriceUnit", this.PriceUnit);
            this.SetParamSimple(map, prefix + "Currency", this.Currency);
            this.SetParamSimple(map, prefix + "CustomProviderName", this.CustomProviderName);
            this.SetParamSimple(map, prefix + "CustomProviderId", this.CustomProviderId);
            this.SetParamSimple(map, prefix + "InputPrice", this.InputPrice);
            this.SetParamSimple(map, prefix + "OutputPrice", this.OutputPrice);
            this.SetParamSimple(map, prefix + "CachedInputPrice", this.CachedInputPrice);
            this.SetParamArrayObj(map, prefix + "Tiers.", this.Tiers);
            this.SetParamArrayObj(map, prefix + "TimePeriods.", this.TimePeriods);
            this.SetParamObj(map, prefix + "DefaultPrice.", this.DefaultPrice);
            this.SetParamArrayObj(map, prefix + "ExtParams.", this.ExtParams);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogVersion", this.CatalogVersion);
            this.SetParamArrayObj(map, prefix + "PriceItems.", this.PriceItems);
        }
    }
}

