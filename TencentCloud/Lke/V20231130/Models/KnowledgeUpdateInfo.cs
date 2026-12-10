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

    public class KnowledgeUpdateInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 共享知识库名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeName")]
        public string KnowledgeName{ get; set; }

        /// <summary>
        /// 共享知识库描述
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("KnowledgeDescription")]
        public string KnowledgeDescription{ get; set; }

        /// <summary>
        /// Embedding模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmbeddingModel")]
        [System.Obsolete]
        public string EmbeddingModel{ get; set; }

        /// <summary>
        /// 问答提取模型
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QaExtractModel")]
        [System.Obsolete]
        public string QaExtractModel{ get; set; }

        /// <summary>
        /// 拥有者id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OwnerStaffId")]
        public string OwnerStaffId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "KnowledgeName", this.KnowledgeName);
            this.SetParamSimple(map, prefix + "KnowledgeDescription", this.KnowledgeDescription);
            this.SetParamSimple(map, prefix + "EmbeddingModel", this.EmbeddingModel);
            this.SetParamSimple(map, prefix + "QaExtractModel", this.QaExtractModel);
            this.SetParamSimple(map, prefix + "OwnerStaffId", this.OwnerStaffId);
        }
    }
}

