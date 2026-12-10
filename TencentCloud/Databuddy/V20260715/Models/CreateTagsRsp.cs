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

namespace TencentCloud.Databuddy.V20260715.Models
{
    using System.Collections.Generic;

    public class CreateTagsRsp : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 响应消息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Message")]
        public string Message{ get; set; }

        /// <summary>
        /// 创建成功的标签ID列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagIds")]
        public string[] TagIds{ get; set; }

        /// <summary>
        /// 标签与标签值的关联关系列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagIdRelation[] Tags{ get; set; }

        /// <summary>
        /// 每个标签的创建结果（顺序与请求 Tags[] 一一对应）
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Items")]
        public CreateTagResultItem[] Items{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Message", this.Message);
            this.SetParamArraySimple(map, prefix + "TagIds.", this.TagIds);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamArrayObj(map, prefix + "Items.", this.Items);
        }
    }
}

