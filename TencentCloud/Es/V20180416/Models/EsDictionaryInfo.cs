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

namespace TencentCloud.Es.V20180416.Models
{
    using System.Collections.Generic;

    public class EsDictionaryInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 启用词词典列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MainDict")]
        public DictInfo[] MainDict{ get; set; }

        /// <summary>
        /// 停用词词典列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Stopwords")]
        public DictInfo[] Stopwords{ get; set; }

        /// <summary>
        /// QQ分词词典列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QQDict")]
        public DictInfo[] QQDict{ get; set; }

        /// <summary>
        /// 同义词词典列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Synonym")]
        public DictInfo[] Synonym{ get; set; }

        /// <summary>
        /// 更新词典类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateType")]
        public string UpdateType{ get; set; }

        /// <summary>
        /// ansj启用词词典列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnsjMain")]
        public DictInfo[] AnsjMain{ get; set; }

        /// <summary>
        /// ansj停用词词典列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnsjStop")]
        public DictInfo[] AnsjStop{ get; set; }

        /// <summary>
        /// ansj歧义词库列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnsjAmbiguity")]
        public DictInfo[] AnsjAmbiguity{ get; set; }

        /// <summary>
        /// ansj同义词词典列表
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AnsjSynonyms")]
        public DictInfo[] AnsjSynonyms{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "MainDict.", this.MainDict);
            this.SetParamArrayObj(map, prefix + "Stopwords.", this.Stopwords);
            this.SetParamArrayObj(map, prefix + "QQDict.", this.QQDict);
            this.SetParamArrayObj(map, prefix + "Synonym.", this.Synonym);
            this.SetParamSimple(map, prefix + "UpdateType", this.UpdateType);
            this.SetParamArrayObj(map, prefix + "AnsjMain.", this.AnsjMain);
            this.SetParamArrayObj(map, prefix + "AnsjStop.", this.AnsjStop);
            this.SetParamArrayObj(map, prefix + "AnsjAmbiguity.", this.AnsjAmbiguity);
            this.SetParamArrayObj(map, prefix + "AnsjSynonyms.", this.AnsjSynonyms);
        }
    }
}

