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

    public class Message : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 角色
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Role")]
        public string Role{ get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Content")]
        public string Content{ get; set; }

        /// <summary>
        /// 思维链内容。
        /// ReasoningConent参数仅支持出参，且只有deepseek-r1模型会返回。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ReasoningContent")]
        public string ReasoningContent{ get; set; }

        /// <summary>
        /// 搜索结果
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SearchResults")]
        public SearchResult[] SearchResults{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Role", this.Role);
            this.SetParamSimple(map, prefix + "Content", this.Content);
            this.SetParamSimple(map, prefix + "ReasoningContent", this.ReasoningContent);
            this.SetParamArrayObj(map, prefix + "SearchResults.", this.SearchResults);
        }
    }
}

