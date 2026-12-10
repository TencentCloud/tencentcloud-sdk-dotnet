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

namespace TencentCloud.Bmlb.V20180625.Models
{
    using System.Collections.Generic;

    public class ModifyL7BackendPortRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 负载均衡实例ID，可通过接口DescribeLoadBalancers查询。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LoadBalancerId")]
        public string LoadBalancerId{ get; set; }

        /// <summary>
        /// 七层监听器实例ID，可通过接口DescribeL7Listeners查询。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ListenerId")]
        public string ListenerId{ get; set; }

        /// <summary>
        /// 转发域名实例ID，可通过接口DescribeL7Rules查询。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DomainId")]
        public string DomainId{ get; set; }

        /// <summary>
        /// 转发路径实例ID，可通过接口DescribeL7Rules查询。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocationId")]
        public string LocationId{ get; set; }

        /// <summary>
        /// 黑石物理机主机ID、虚拟机IP或者是半托管主机ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 已绑定的主机端口。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public long? Port{ get; set; }

        /// <summary>
        /// 新的主机端口，可选值1~65535。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NewPort")]
        public long? NewPort{ get; set; }

        /// <summary>
        /// 绑定类型。0：物理机 1：虚拟机 2：半托管机器
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BindType")]
        public long? BindType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "LoadBalancerId", this.LoadBalancerId);
            this.SetParamSimple(map, prefix + "ListenerId", this.ListenerId);
            this.SetParamSimple(map, prefix + "DomainId", this.DomainId);
            this.SetParamSimple(map, prefix + "LocationId", this.LocationId);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "NewPort", this.NewPort);
            this.SetParamSimple(map, prefix + "BindType", this.BindType);
        }
    }
}

