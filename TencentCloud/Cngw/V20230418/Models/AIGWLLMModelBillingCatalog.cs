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

    public class AIGWLLMModelBillingCatalog : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 目录稳定ID，新ID为32位无连字符UUID，客户端使用返回值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogId")]
        public string CatalogId{ get; set; }

        /// <summary>
        /// 目录版本，保存单价时原样提交。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CatalogVersion")]
        public ulong? CatalogVersion{ get; set; }

        /// <summary>
        /// 供应商type标识。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Provider")]
        public string Provider{ get; set; }

        /// <summary>
        /// 模型ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ModelName")]
        public string ModelName{ get; set; }

        /// <summary>
        /// 目录模型展示名。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisplayName")]
        public string DisplayName{ get; set; }

        /// <summary>
        /// 非Chat场景：Embedding / Rerank / Video / ASR / TTS / Image。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SceneType")]
        public string SceneType{ get; set; }

        /// <summary>
        /// 可选计价单位数组，非空且不重复，仅包含同量纲已适配单位；创建单价选择一个PriceUnit提交。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceUnits")]
        public string[] PriceUnits{ get; set; }

        /// <summary>
        /// 操作展示信息，不参与计费选择。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportedOperations")]
        public string[] SupportedOperations{ get; set; }

        /// <summary>
        /// 固定计费项定义，不返回Unit、Metric或Conditions。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PriceItemDefinitions")]
        public AIGWLLMModelBillingItemDefinition[] PriceItemDefinitions{ get; set; }

        /// <summary>
        /// 最低网关版本，本期多模态计价至少为3.9.9。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MinGatewayVersion")]
        public string MinGatewayVersion{ get; set; }

        /// <summary>
        /// 目录是否可用，当前只返回可用项。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Available")]
        public bool? Available{ get; set; }

        /// <summary>
        /// 不可用原因；当前会过滤不可用目录，此字段通常省略。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UnavailableReason")]
        public string UnavailableReason{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "CatalogId", this.CatalogId);
            this.SetParamSimple(map, prefix + "CatalogVersion", this.CatalogVersion);
            this.SetParamSimple(map, prefix + "Provider", this.Provider);
            this.SetParamSimple(map, prefix + "ModelName", this.ModelName);
            this.SetParamSimple(map, prefix + "DisplayName", this.DisplayName);
            this.SetParamSimple(map, prefix + "SceneType", this.SceneType);
            this.SetParamArraySimple(map, prefix + "PriceUnits.", this.PriceUnits);
            this.SetParamArraySimple(map, prefix + "SupportedOperations.", this.SupportedOperations);
            this.SetParamArrayObj(map, prefix + "PriceItemDefinitions.", this.PriceItemDefinitions);
            this.SetParamSimple(map, prefix + "MinGatewayVersion", this.MinGatewayVersion);
            this.SetParamSimple(map, prefix + "Available", this.Available);
            this.SetParamSimple(map, prefix + "UnavailableReason", this.UnavailableReason);
        }
    }
}

