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

namespace TencentCloud.Vpc.V20170312.Models
{
    using System.Collections.Generic;

    public class EndPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 终端节点ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointId")]
        public string EndPointId{ get; set; }

        /// <summary>
        /// VPC唯一ID。可通过[DescribeVpcs](https://cloud.tencent.com/document/product/215/15778)接口获取。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 子网ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// APPID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointOwner")]
        public string EndPointOwner{ get; set; }

        /// <summary>
        /// 终端节点名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointName")]
        public string EndPointName{ get; set; }

        /// <summary>
        /// 终端节点服务的VPCID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceVpcId")]
        public string ServiceVpcId{ get; set; }

        /// <summary>
        /// 终端节点服务的VIP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceVip")]
        public string ServiceVip{ get; set; }

        /// <summary>
        /// 终端节点服务的ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointServiceId")]
        public string EndPointServiceId{ get; set; }

        /// <summary>
        /// 终端节点的VIP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndPointVip")]
        public string EndPointVip{ get; set; }

        /// <summary>
        /// 终端节点状态，ACTIVE：可用，PENDING：待接受，ACCEPTING：接受中，REJECTED：已拒绝，FAILED：失败。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// 创建时间。格式：YYYY-MM-DD HH:MM:SS。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 终端节点绑定的安全组实例ID列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupSet")]
        public string[] GroupSet{ get; set; }

        /// <summary>
        /// 终端节点服务名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceName")]
        public string ServiceName{ get; set; }

        /// <summary>
        /// CDC 集群唯一 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CdcId")]
        public string CdcId{ get; set; }

        /// <summary>
        /// 标签键值对。	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }

        /// <summary>
        /// 删除保护。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TerminationProtection")]
        public bool? TerminationProtection{ get; set; }

        /// <summary>
        /// 流量保护。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficProtection")]
        public bool? TrafficProtection{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EndPointId", this.EndPointId);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "EndPointOwner", this.EndPointOwner);
            this.SetParamSimple(map, prefix + "EndPointName", this.EndPointName);
            this.SetParamSimple(map, prefix + "ServiceVpcId", this.ServiceVpcId);
            this.SetParamSimple(map, prefix + "ServiceVip", this.ServiceVip);
            this.SetParamSimple(map, prefix + "EndPointServiceId", this.EndPointServiceId);
            this.SetParamSimple(map, prefix + "EndPointVip", this.EndPointVip);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArraySimple(map, prefix + "GroupSet.", this.GroupSet);
            this.SetParamSimple(map, prefix + "ServiceName", this.ServiceName);
            this.SetParamSimple(map, prefix + "CdcId", this.CdcId);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
            this.SetParamSimple(map, prefix + "TerminationProtection", this.TerminationProtection);
            this.SetParamSimple(map, prefix + "TrafficProtection", this.TrafficProtection);
        }
    }
}

