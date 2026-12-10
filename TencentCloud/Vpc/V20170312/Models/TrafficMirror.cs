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

    public class TrafficMirror : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// VPC实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 流量镜像实例。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorId")]
        public string TrafficMirrorId{ get; set; }

        /// <summary>
        /// 流量镜像名字。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorName")]
        public string TrafficMirrorName{ get; set; }

        /// <summary>
        /// 流量镜像描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TrafficMirrorDescribe")]
        public string TrafficMirrorDescribe{ get; set; }

        /// <summary>
        /// 流量镜像状态。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// 流量镜像采集方向。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public string Direction{ get; set; }

        /// <summary>
        /// 流量镜像采集对象。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectorSrcs")]
        public string[] CollectorSrcs{ get; set; }

        /// <summary>
        /// 流量镜像过滤的nat网关实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NatId")]
        public string NatId{ get; set; }

        /// <summary>
        /// 流量镜像过滤的五元组规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectorNormalFilters")]
        public TrafficMirrorFilter[] CollectorNormalFilters{ get; set; }

        /// <summary>
        /// 流量镜接收目标。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CollectorTarget")]
        public TrafficMirrorTarget CollectorTarget{ get; set; }

        /// <summary>
        /// 流量镜像创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 流量镜像的类型。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public string Type{ get; set; }

        /// <summary>
        /// 流量镜像所属的子网ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 流量镜接收目标资源信息，当接收目标为ENI和CLB时返回。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetInfo")]
        public TrafficMirrorTargetResourceInfo[] TargetInfo{ get; set; }

        /// <summary>
        /// 流量镜像入站过滤规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IngressFilterRules")]
        public TrafficMirrorFilter[] IngressFilterRules{ get; set; }

        /// <summary>
        /// 流量镜像出站过滤规则。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EgressFilterRules")]
        public TrafficMirrorFilter[] EgressFilterRules{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "TrafficMirrorId", this.TrafficMirrorId);
            this.SetParamSimple(map, prefix + "TrafficMirrorName", this.TrafficMirrorName);
            this.SetParamSimple(map, prefix + "TrafficMirrorDescribe", this.TrafficMirrorDescribe);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamArraySimple(map, prefix + "CollectorSrcs.", this.CollectorSrcs);
            this.SetParamSimple(map, prefix + "NatId", this.NatId);
            this.SetParamArrayObj(map, prefix + "CollectorNormalFilters.", this.CollectorNormalFilters);
            this.SetParamObj(map, prefix + "CollectorTarget.", this.CollectorTarget);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "TargetInfo.", this.TargetInfo);
            this.SetParamArrayObj(map, prefix + "IngressFilterRules.", this.IngressFilterRules);
            this.SetParamArrayObj(map, prefix + "EgressFilterRules.", this.EgressFilterRules);
        }
    }
}

