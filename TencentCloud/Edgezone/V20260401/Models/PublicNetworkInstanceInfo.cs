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

namespace TencentCloud.Edgezone.V20260401.Models
{
    using System.Collections.Generic;

    public class PublicNetworkInstanceInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>公网实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInstanceId")]
        public string NetworkInstanceId{ get; set; }

        /// <summary>
        /// <p>可用区ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>公网实例名称</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetworkInstanceName")]
        public string NetworkInstanceName{ get; set; }

        /// <summary>
        /// <p>带宽，单位Mbps</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public long? Bandwidth{ get; set; }

        /// <summary>
        /// <p>线路信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Line")]
        public string Line{ get; set; }

        /// <summary>
        /// <p>路由模式，枚举值：STATIC、BGP、OSPF</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RouteMode")]
        public string RouteMode{ get; set; }

        /// <summary>
        /// <p>BGP AS号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpAsNumber")]
        public ulong? BgpAsNumber{ get; set; }

        /// <summary>
        /// <p>BGP密码</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpPassword")]
        public string BgpPassword{ get; set; }

        /// <summary>
        /// <p>关联的物理服务器数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ServerCount")]
        public long? ServerCount{ get; set; }

        /// <summary>
        /// <p>已申请的Ipv4数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv4Count")]
        public long? Ipv4Count{ get; set; }

        /// <summary>
        /// <p>已申请的Ipv6数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv6Count")]
        public long? Ipv6Count{ get; set; }

        /// <summary>
        /// <p>关联的Ipv4网段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv4CidrSet")]
        public PublicNetworkSegment[] Ipv4CidrSet{ get; set; }

        /// <summary>
        /// <p>关联的Ipv6网段</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Ipv6CidrSet")]
        public PublicNetworkSegment[] Ipv6CidrSet{ get; set; }

        /// <summary>
        /// <p>公网实例创建时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedAt")]
        public string CreatedAt{ get; set; }

        /// <summary>
        /// <p>公网实例修改时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdatedAt")]
        public string UpdatedAt{ get; set; }

        /// <summary>
        /// <p>公网实例类型</p><p>枚举值：</p><ul><li>STANDARD： 标准型公网实例</li><li>CUSTOM： 自定义型公网实例</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceType")]
        public string InstanceType{ get; set; }

        /// <summary>
        /// <p>腾讯侧AS号，仅BGP模式有值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TencentSideAs")]
        public ulong? TencentSideAs{ get; set; }

        /// <summary>
        /// <p>租户侧AS号</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TenantSideAs")]
        public ulong? TenantSideAs{ get; set; }

        /// <summary>
        /// <p>BGP邻居remote-as，仅BGP模式有值</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NeighborRemoteAs")]
        public ulong? NeighborRemoteAs{ get; set; }

        /// <summary>
        /// <p>BGP模式邻居地址</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BgpNeighborAddress")]
        public BgpNeighborAddress BgpNeighborAddress{ get; set; }

        /// <summary>
        /// <p>用户 ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public string AppId{ get; set; }

        /// <summary>
        /// <p>OSPF Area ID</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfAreaId")]
        public ulong? OspfAreaId{ get; set; }

        /// <summary>
        /// <p>OSPF hello 间隔（秒）</p><p>默认值：1</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfHelloInterval")]
        public ulong? OspfHelloInterval{ get; set; }

        /// <summary>
        /// <p>OSPF dead 间隔（秒）</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfDeadInterval")]
        public ulong? OspfDeadInterval{ get; set; }

        /// <summary>
        /// <p>OSPF MD5 认证密码，创建时一次确定，不支持修改和删除</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfMd5Password")]
        public string OspfMd5Password{ get; set; }

        /// <summary>
        /// <p>腾讯侧 OSPF router-id</p>
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OspfRouterId")]
        public string OspfRouterId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "NetworkInstanceId", this.NetworkInstanceId);
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "NetworkInstanceName", this.NetworkInstanceName);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamSimple(map, prefix + "Line", this.Line);
            this.SetParamSimple(map, prefix + "RouteMode", this.RouteMode);
            this.SetParamSimple(map, prefix + "BgpAsNumber", this.BgpAsNumber);
            this.SetParamSimple(map, prefix + "BgpPassword", this.BgpPassword);
            this.SetParamSimple(map, prefix + "ServerCount", this.ServerCount);
            this.SetParamSimple(map, prefix + "Ipv4Count", this.Ipv4Count);
            this.SetParamSimple(map, prefix + "Ipv6Count", this.Ipv6Count);
            this.SetParamArrayObj(map, prefix + "Ipv4CidrSet.", this.Ipv4CidrSet);
            this.SetParamArrayObj(map, prefix + "Ipv6CidrSet.", this.Ipv6CidrSet);
            this.SetParamSimple(map, prefix + "CreatedAt", this.CreatedAt);
            this.SetParamSimple(map, prefix + "UpdatedAt", this.UpdatedAt);
            this.SetParamSimple(map, prefix + "InstanceType", this.InstanceType);
            this.SetParamSimple(map, prefix + "TencentSideAs", this.TencentSideAs);
            this.SetParamSimple(map, prefix + "TenantSideAs", this.TenantSideAs);
            this.SetParamSimple(map, prefix + "NeighborRemoteAs", this.NeighborRemoteAs);
            this.SetParamObj(map, prefix + "BgpNeighborAddress.", this.BgpNeighborAddress);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "OspfAreaId", this.OspfAreaId);
            this.SetParamSimple(map, prefix + "OspfHelloInterval", this.OspfHelloInterval);
            this.SetParamSimple(map, prefix + "OspfDeadInterval", this.OspfDeadInterval);
            this.SetParamSimple(map, prefix + "OspfMd5Password", this.OspfMd5Password);
            this.SetParamSimple(map, prefix + "OspfRouterId", this.OspfRouterId);
        }
    }
}

