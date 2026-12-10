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

    public class SslVpnSever : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// VPC实例ID.
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// SSL-VPN-SERVER 实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnServerId")]
        public string SslVpnServerId{ get; set; }

        /// <summary>
        /// VPN 实例ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpnGatewayId")]
        public string VpnGatewayId{ get; set; }

        /// <summary>
        /// SSL-VPN-SERVER name。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnServerName")]
        public string SslVpnServerName{ get; set; }

        /// <summary>
        /// 本端地址段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LocalAddress")]
        public string[] LocalAddress{ get; set; }

        /// <summary>
        /// 客户端地址段。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemoteAddress")]
        public string RemoteAddress{ get; set; }

        /// <summary>
        /// 客户端最大连接数。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxConnection")]
        public ulong? MaxConnection{ get; set; }

        /// <summary>
        /// SSL-VPN 网关公网IP。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WanIp")]
        public string WanIp{ get; set; }

        /// <summary>
        /// SSL VPN服务端监听协议
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnProtocol")]
        public string SslVpnProtocol{ get; set; }

        /// <summary>
        /// SSL VPN服务端监听协议端口
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SslVpnPort")]
        public ulong? SslVpnPort{ get; set; }

        /// <summary>
        /// 加密算法。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EncryptAlgorithm")]
        public string EncryptAlgorithm{ get; set; }

        /// <summary>
        /// 认证算法。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntegrityAlgorithm")]
        public string IntegrityAlgorithm{ get; set; }

        /// <summary>
        /// 是否支持压缩。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Compress")]
        public ulong? Compress{ get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// SSL-VPN-SERVER 创建状态。
        /// 0 创建中
        /// 1 创建出错
        /// 2 更新中
        /// 3 更新出错
        /// 4 销毁中
        /// 5 销毁出错
        /// 6 已连通
        /// 7 未知
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public ulong? State{ get; set; }

        /// <summary>
        /// 是否开启SSO认证。1：开启  0： 不开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SsoEnabled")]
        public ulong? SsoEnabled{ get; set; }

        /// <summary>
        /// EIAM应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EiamApplicationId")]
        public string EiamApplicationId{ get; set; }

        /// <summary>
        /// 是否开启策略控制。0：不开启 1： 开启
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPolicyEnabled")]
        public ulong? AccessPolicyEnabled{ get; set; }

        /// <summary>
        /// 策略信息
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPolicy")]
        public AccessPolicy[] AccessPolicy{ get; set; }

        /// <summary>
        /// CAM服务提供商Name
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SpName")]
        public string SpName{ get; set; }

        /// <summary>
        /// DNS Server地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DnsServers")]
        public DnsServers DnsServers{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SslVpnServerId", this.SslVpnServerId);
            this.SetParamSimple(map, prefix + "VpnGatewayId", this.VpnGatewayId);
            this.SetParamSimple(map, prefix + "SslVpnServerName", this.SslVpnServerName);
            this.SetParamArraySimple(map, prefix + "LocalAddress.", this.LocalAddress);
            this.SetParamSimple(map, prefix + "RemoteAddress", this.RemoteAddress);
            this.SetParamSimple(map, prefix + "MaxConnection", this.MaxConnection);
            this.SetParamSimple(map, prefix + "WanIp", this.WanIp);
            this.SetParamSimple(map, prefix + "SslVpnProtocol", this.SslVpnProtocol);
            this.SetParamSimple(map, prefix + "SslVpnPort", this.SslVpnPort);
            this.SetParamSimple(map, prefix + "EncryptAlgorithm", this.EncryptAlgorithm);
            this.SetParamSimple(map, prefix + "IntegrityAlgorithm", this.IntegrityAlgorithm);
            this.SetParamSimple(map, prefix + "Compress", this.Compress);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "SsoEnabled", this.SsoEnabled);
            this.SetParamSimple(map, prefix + "EiamApplicationId", this.EiamApplicationId);
            this.SetParamSimple(map, prefix + "AccessPolicyEnabled", this.AccessPolicyEnabled);
            this.SetParamArrayObj(map, prefix + "AccessPolicy.", this.AccessPolicy);
            this.SetParamSimple(map, prefix + "SpName", this.SpName);
            this.SetParamObj(map, prefix + "DnsServers.", this.DnsServers);
        }
    }
}

