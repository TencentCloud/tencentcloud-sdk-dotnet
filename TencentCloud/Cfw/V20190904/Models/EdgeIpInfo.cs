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

    public class EdgeIpInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>公网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIp")]
        public string PublicIp{ get; set; }

        /// <summary>
        /// <p>公网 IP 类型 1 公网,2 弹性,3 弹性ipv6,4 anycastIP, 6 HighQualityEIP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PublicIpType")]
        public long? PublicIpType{ get; set; }

        /// <summary>
        /// <p>实例ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// <p>实例名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceName")]
        public string InstanceName{ get; set; }

        /// <summary>
        /// <p>内网IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IntranetIp")]
        public string IntranetIp{ get; set; }

        /// <summary>
        /// <p>资产类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AssetType")]
        public string AssetType{ get; set; }

        /// <summary>
        /// <p>地域</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Region")]
        public string Region{ get; set; }

        /// <summary>
        /// <p>风险端口数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PortRiskCount")]
        public long? PortRiskCount{ get; set; }

        /// <summary>
        /// <p>最近扫描时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastScanTime")]
        public string LastScanTime{ get; set; }

        /// <summary>
        /// <p>是否为region eip<br>0 不为region eip，不能选择串行<br>1 为region eip 可以选择串行</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsRegionEip")]
        public long? IsRegionEip{ get; set; }

        /// <summary>
        /// <p>EIP 所关联的VPC</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// <p>0: 该地域暂未支持串行<br>1: 该用户未在该地域配置串行带宽<br>2: 该用户已在该地域配置串行带宽，可以开启串行开关</p><ol start="3"><li>该地域可以支持串行，但是未部署公共集群</li></ol>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSerialRegion")]
        public long? IsSerialRegion{ get; set; }

        /// <summary>
        /// <p>0: 不是公网CLB 可以开启串行开关<br>1: 是公网CLB 不可以开启串行开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPublicClb")]
        public long? IsPublicClb{ get; set; }

        /// <summary>
        /// <p>0: 开启开关时提示要创建私有连接。<br>1: 关闭该开关时提示删除私有连接。<br>如果大于 1: 关闭开关 、开启开关不需提示创建删除私有连接。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointBindEipNum")]
        public long? EndpointBindEipNum{ get; set; }

        /// <summary>
        /// <p>扫描深度</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanMode")]
        public string ScanMode{ get; set; }

        /// <summary>
        /// <p>扫描状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ScanStatus")]
        public long? ScanStatus{ get; set; }

        /// <summary>
        /// <p>开关状态<br>0 : 关闭<br>1 : 开启<br>2 : 开启中<br>3 : 关闭中<br>4 : 异常</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// <p>私有连接ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointId")]
        public string EndpointId{ get; set; }

        /// <summary>
        /// <p>私有连接IP</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndpointIp")]
        public string EndpointIp{ get; set; }

        /// <summary>
        /// <p>0 : 旁路<br>1 : 串行<br>2 : 正在模式切换</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchMode")]
        public ulong? SwitchMode{ get; set; }

        /// <summary>
        /// <p>开关权重</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchWeight")]
        public long? SwitchWeight{ get; set; }

        /// <summary>
        /// <p>域名化CLB的域名</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Domain")]
        public string Domain{ get; set; }

        /// <summary>
        /// <p>IP超量状态</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OverUsedStatus")]
        public long? OverUsedStatus{ get; set; }

        /// <summary>
        /// <p>0 都不支持<br>1 支持旁路<br>2 支持串行<br>3 旁路串行都支持</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SwitchSupportType")]
        public long? SwitchSupportType{ get; set; }

        /// <summary>
        /// <p>资产状态展示</p><p>枚举值：</p><ul><li>0： 资产状态未同步</li><li>1： 资产状态已同步</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EipChecked")]
        public long? EipChecked{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PublicIp", this.PublicIp);
            this.SetParamSimple(map, prefix + "PublicIpType", this.PublicIpType);
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "InstanceName", this.InstanceName);
            this.SetParamSimple(map, prefix + "IntranetIp", this.IntranetIp);
            this.SetParamSimple(map, prefix + "AssetType", this.AssetType);
            this.SetParamSimple(map, prefix + "Region", this.Region);
            this.SetParamSimple(map, prefix + "PortRiskCount", this.PortRiskCount);
            this.SetParamSimple(map, prefix + "LastScanTime", this.LastScanTime);
            this.SetParamSimple(map, prefix + "IsRegionEip", this.IsRegionEip);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "IsSerialRegion", this.IsSerialRegion);
            this.SetParamSimple(map, prefix + "IsPublicClb", this.IsPublicClb);
            this.SetParamSimple(map, prefix + "EndpointBindEipNum", this.EndpointBindEipNum);
            this.SetParamSimple(map, prefix + "ScanMode", this.ScanMode);
            this.SetParamSimple(map, prefix + "ScanStatus", this.ScanStatus);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "EndpointId", this.EndpointId);
            this.SetParamSimple(map, prefix + "EndpointIp", this.EndpointIp);
            this.SetParamSimple(map, prefix + "SwitchMode", this.SwitchMode);
            this.SetParamSimple(map, prefix + "SwitchWeight", this.SwitchWeight);
            this.SetParamSimple(map, prefix + "Domain", this.Domain);
            this.SetParamSimple(map, prefix + "OverUsedStatus", this.OverUsedStatus);
            this.SetParamSimple(map, prefix + "SwitchSupportType", this.SwitchSupportType);
            this.SetParamSimple(map, prefix + "EipChecked", this.EipChecked);
        }
    }
}

