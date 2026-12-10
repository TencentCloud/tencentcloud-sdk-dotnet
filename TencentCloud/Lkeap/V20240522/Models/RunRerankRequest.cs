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

namespace TencentCloud.Lkeap.V20240522.Models
{
    using System.Collections.Generic;

    public class RunRerankRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 说明：查询内容
        /// 备注：用于匹配的query
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Query")]
        public string Query{ get; set; }

        /// <summary>
        /// 说明：文档列表
        /// 备注：最多60个，Query字段和Docs字段的总长度上限为2000字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Docs")]
        public string[] Docs{ get; set; }

        /// <summary>
        /// 说明：模型名称
        /// 备注：仅一个模型可选
        /// 默认值：lke-reranker-base
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Model")]
        public string Model{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Query", this.Query);
            this.SetParamArraySimple(map, prefix + "Docs.", this.Docs);
            this.SetParamSimple(map, prefix + "Model", this.Model);
        }
    }
}

