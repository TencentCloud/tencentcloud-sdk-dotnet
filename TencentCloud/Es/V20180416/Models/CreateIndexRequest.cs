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

    public class CreateIndexRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// ES集群ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 创建的索引类型。auto：自治索引；normal：普通索引
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexType")]
        public string IndexType{ get; set; }

        /// <summary>
        /// 创建的索引名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexName")]
        public string IndexName{ get; set; }

        /// <summary>
        /// 【必填】创建的索引元数据JSON，如mappings、settings
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IndexMetaJson")]
        public string IndexMetaJson{ get; set; }

        /// <summary>
        /// 集群访问用户名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Username")]
        public string Username{ get; set; }

        /// <summary>
        /// 集群访问密码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Password")]
        public string Password{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "IndexType", this.IndexType);
            this.SetParamSimple(map, prefix + "IndexName", this.IndexName);
            this.SetParamSimple(map, prefix + "IndexMetaJson", this.IndexMetaJson);
            this.SetParamSimple(map, prefix + "Username", this.Username);
            this.SetParamSimple(map, prefix + "Password", this.Password);
        }
    }
}

