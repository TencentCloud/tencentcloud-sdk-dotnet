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

namespace TencentCloud.Lke.V20231130.Models
{
    using System.Collections.Generic;

    public class SearchStrategy : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 检索策略类型 0:混合检索，1：语义检索
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StrategyType")]
        public ulong? StrategyType{ get; set; }

        /// <summary>
        /// Excel检索增强开关, false关闭，true打开
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TableEnhancement")]
        public bool? TableEnhancement{ get; set; }

        /// <summary>
        /// 向量模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmbeddingModel")]
        public string EmbeddingModel{ get; set; }

        /// <summary>
        /// 结果重排序开关， on打开，off关闭
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RerankModelSwitch")]
        public string RerankModelSwitch{ get; set; }

        /// <summary>
        /// 结果重排序模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RerankModel")]
        public string RerankModel{ get; set; }

        /// <summary>
        /// NL2SQL模型配置
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatureLanguageToSqlModelConfig")]
        public NL2SQLModelConfig NatureLanguageToSqlModelConfig{ get; set; }

        /// <summary>
        /// 是否开启图谱检索
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GraphRetrieval")]
        public bool? GraphRetrieval{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "StrategyType", this.StrategyType);
            this.SetParamSimple(map, prefix + "TableEnhancement", this.TableEnhancement);
            this.SetParamSimple(map, prefix + "EmbeddingModel", this.EmbeddingModel);
            this.SetParamSimple(map, prefix + "RerankModelSwitch", this.RerankModelSwitch);
            this.SetParamSimple(map, prefix + "RerankModel", this.RerankModel);
            this.SetParamObj(map, prefix + "NatureLanguageToSqlModelConfig.", this.NatureLanguageToSqlModelConfig);
            this.SetParamSimple(map, prefix + "GraphRetrieval", this.GraphRetrieval);
        }
    }
}

