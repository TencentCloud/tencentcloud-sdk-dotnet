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

namespace TencentCloud.Cfw.V20190904.Models
{
    using System.Collections.Generic;

    public class SecurityGroupListData : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 单/双向下发，0:单向下发，1：双向下发
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BothWay")]
        public ulong? BothWay{ get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Detail")]
        public string Detail{ get; set; }

        /// <summary>
        /// 执行顺序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderIndex")]
        public ulong? OrderIndex{ get; set; }

        /// <summary>
        /// 目的端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Port")]
        public string Port{ get; set; }

        /// <summary>
        /// 协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Protocol")]
        public string Protocol{ get; set; }

        /// <summary>
        /// 访问源
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceId")]
        public string SourceId{ get; set; }

        /// <summary>
        /// 访问源类型，默认为0，1: VPC, 2: SUBNET, 3: CVM, 4: CLB, 5: ENI, 6: CDB, 7: 参数模板, 100: 资源组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SourceType")]
        public ulong? SourceType{ get; set; }

        /// <summary>
        /// 策略, 1：阻断，2：放行
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Strategy")]
        public ulong? Strategy{ get; set; }

        /// <summary>
        /// 访问目的
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetId")]
        public string TargetId{ get; set; }

        /// <summary>
        /// 访问目的类型，默认为0，1: VPC, 2: SUBNET, 3: CVM, 4: CLB, 5: ENI, 6: CDB, 7: 参数模板, 100:资源组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TargetType")]
        public ulong? TargetType{ get; set; }

        /// <summary>
        /// 资产分组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGroupNameIn")]
        public string AssetGroupNameIn{ get; set; }

        /// <summary>
        /// 资产分组名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetGroupNameOut")]
        public string AssetGroupNameOut{ get; set; }

        /// <summary>
        /// 生成双向下发规则
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BothWayInfo")]
        public SecurityGroupBothWayInfo[] BothWayInfo{ get; set; }

        /// <summary>
        /// 掩码地址，多个以英文逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cidr")]
        public string Cidr{ get; set; }

        /// <summary>
        /// 方向，0：出站，1：入站，默认1
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Direction")]
        public ulong? Direction{ get; set; }

        /// <summary>
        /// 规则ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Id")]
        public ulong? Id{ get; set; }

        /// <summary>
        /// 实例名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// 是否是正常规则，0：正常，1：异常
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsNew")]
        public ulong? IsNew{ get; set; }

        /// <summary>
        /// 模板名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ParameterName")]
        public string ParameterName{ get; set; }

        /// <summary>
        /// 内网IP，多个以英文逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PrivateIp")]
        public string PrivateIp{ get; set; }

        /// <summary>
        /// 端口协议类型参数模板名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolPortName")]
        public string ProtocolPortName{ get; set; }

        /// <summary>
        /// 是否使用端口协议模板，0：否，1：是
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ProtocolPortType")]
        public ulong? ProtocolPortType{ get; set; }

        /// <summary>
        /// 公网IP，多个以英文逗号分隔
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// 地域
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// 端口协议类型参数模板id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServiceTemplateId")]
        public string ServiceTemplateId{ get; set; }

        /// <summary>
        /// 是否开关开启，0：未开启，1：开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// 子网ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 安全组规则唯一标识 ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uuid")]
        public string Uuid{ get; set; }

        /// <summary>
        /// 私有网络ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "BothWay", this.BothWay);
            this.SetParamSimple(map, prefix + "Detail", this.Detail);
            this.SetParamSimple(map, prefix + "OrderIndex", this.OrderIndex);
            this.SetParamSimple(map, prefix + "Port", this.Port);
            this.SetParamSimple(map, prefix + "Protocol", this.Protocol);
            this.SetParamSimple(map, prefix + "SourceId", this.SourceId);
            this.SetParamSimple(map, prefix + "SourceType", this.SourceType);
            this.SetParamSimple(map, prefix + "Strategy", this.Strategy);
            this.SetParamSimple(map, prefix + "TargetId", this.TargetId);
            this.SetParamSimple(map, prefix + "TargetType", this.TargetType);
            this.SetParamSimple(map, prefix + "AssetGroupNameIn", this.AssetGroupNameIn);
            this.SetParamSimple(map, prefix + "AssetGroupNameOut", this.AssetGroupNameOut);
            this.SetParamArrayObj(map, prefix + "BothWayInfo.", this.BothWayInfo);
            this.SetParamSimple(map, prefix + "Cidr", this.Cidr);
            this.SetParamSimple(map, prefix + "Direction", this.Direction);
            this.SetParamSimple(map, prefix + "Id", this.Id);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "IsNew", this.IsNew);
            this.SetParamSimple(map, prefix + "ParameterName", this.ParameterName);
            this.SetParamSimple(map, prefix + "PrivateIp", this.PrivateIp);
            this.SetParamSimple(map, prefix + "ProtocolPortName", this.ProtocolPortName);
            this.SetParamSimple(map, prefix + "ProtocolPortType", this.ProtocolPortType);
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "ServiceTemplateId", this.ServiceTemplateId);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "Uuid", this.Uuid);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
        }
    }
}

