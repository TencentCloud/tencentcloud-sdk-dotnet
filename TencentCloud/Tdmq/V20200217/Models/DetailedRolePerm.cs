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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class DetailedRolePerm : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 权限对应的资源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resource")]
        public string Resource{ get; set; }

        /// <summary>
        /// 是否开启生产权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermWrite")]
        public bool? PermWrite{ get; set; }

        /// <summary>
        /// 是否开启消费权限
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PermRead")]
        public bool? PermRead{ get; set; }

        /// <summary>
        /// 授权资源类型，枚举值如下：
        /// - Topic：主题维度
        /// - Group：消费组维度
        /// - Cluster：集群维度（默认值）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceType")]
        public string ResourceType{ get; set; }

        /// <summary>
        /// 资源备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Resource", this.Resource);
            this.SetParamSimple(map, prefix + "PermWrite", this.PermWrite);
            this.SetParamSimple(map, prefix + "PermRead", this.PermRead);
            this.SetParamSimple(map, prefix + "ResourceType", this.ResourceType);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

