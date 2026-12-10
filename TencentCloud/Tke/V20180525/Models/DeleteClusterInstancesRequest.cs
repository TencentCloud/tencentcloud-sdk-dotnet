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

namespace TencentCloud.Tke.V20180525.Models
{
    using System.Collections.Generic;

    public class DeleteClusterInstancesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 集群ID（请登录 [TKE 控制台](https://console.cloud.tencent.com/tke2) 获取集群 ID ）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClusterId")]
        public string ClusterId{ get; set; }

        /// <summary>
        /// 主机 InstanceId 列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// 集群实例删除时的策略：terminate（销毁实例，仅支持按量计费云主机实例） retain （仅移除，保留实例）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceDeleteMode")]
        public string InstanceDeleteMode{ get; set; }

        /// <summary>
        /// 是否强制删除(当节点在初始化时，可以指定参数为TRUE)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ForceDelete")]
        public bool? ForceDelete{ get; set; }

        /// <summary>
        /// 集群删除时资源的删除策略，目前支持CBS（默认保留CBS）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ResourceDeleteOptions")]
        public ResourceDeleteOption[] ResourceDeleteOptions{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ClusterId", this.ClusterId);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamSimple(map, prefix + "InstanceDeleteMode", this.InstanceDeleteMode);
            this.SetParamSimple(map, prefix + "ForceDelete", this.ForceDelete);
            this.SetParamArrayObj(map, prefix + "ResourceDeleteOptions.", this.ResourceDeleteOptions);
        }
    }
}

