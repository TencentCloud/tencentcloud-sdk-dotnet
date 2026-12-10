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

    public class NetDetect : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// `VPC`实例`ID`。形如：`vpc-12345678`
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// `VPC`实例名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcName")]
        public string VpcName{ get; set; }

        /// <summary>
        /// 子网实例ID。形如：subnet-12345678。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 子网实例名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetName")]
        public string SubnetName{ get; set; }

        /// <summary>
        /// 网络探测实例ID。形如：netd-12345678。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetDetectId")]
        public string NetDetectId{ get; set; }

        /// <summary>
        /// 网络探测名称，最大长度不能超过60个字节。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetDetectName")]
        public string NetDetectName{ get; set; }

        /// <summary>
        /// 探测目的IPv4地址数组，最多两个。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectDestinationIp")]
        public string[] DetectDestinationIp{ get; set; }

        /// <summary>
        /// 系统自动分配的探测源IPv4数组。长度为2。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DetectSourceIp")]
        public string[] DetectSourceIp{ get; set; }

        /// <summary>
        /// 下一跳类型，目前我们支持的类型有：
        /// VPN：VPN网关；
        /// DIRECTCONNECT：专线网关；
        /// PEERCONNECTION：对等连接；
        /// NAT：NAT网关；
        /// NORMAL_CVM：普通云服务器；
        /// CCN：云联网网关；
        /// NONEXTHOP：无下一跳；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextHopType")]
        public string NextHopType{ get; set; }

        /// <summary>
        /// 下一跳目的网关，取值与“下一跳类型”相关：
        /// 下一跳类型为VPN，取值VPN网关ID，形如：vpngw-12345678；
        /// 下一跳类型为DIRECTCONNECT，取值专线网关ID，形如：dcg-12345678；
        /// 下一跳类型为PEERCONNECTION，取值对等连接ID，形如：pcx-12345678；
        /// 下一跳类型为NAT，取值Nat网关，形如：nat-12345678；
        /// 下一跳类型为NORMAL_CVM，取值云服务器IPv4地址，形如：10.0.0.12；
        /// 下一跳类型为CCN，取值云联网ID，形如：ccn-12345678；
        /// 下一跳类型为NONEXTHOP，指定网络探测为无下一跳的网络探测，添加和修改时，不需要指定值，查询时值为空字符串；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextHopDestination")]
        public string NextHopDestination{ get; set; }

        /// <summary>
        /// 下一跳网关名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NextHopName")]
        public string NextHopName{ get; set; }

        /// <summary>
        /// 网络探测描述。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NetDetectDescription")]
        public string NetDetectDescription{ get; set; }

        /// <summary>
        /// 创建时间。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// 标签键值对。	
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TagSet")]
        public Tag[] TagSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "VpcName", this.VpcName);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamSimple(map, prefix + "SubnetName", this.SubnetName);
            this.SetParamSimple(map, prefix + "NetDetectId", this.NetDetectId);
            this.SetParamSimple(map, prefix + "NetDetectName", this.NetDetectName);
            this.SetParamArraySimple(map, prefix + "DetectDestinationIp.", this.DetectDestinationIp);
            this.SetParamArraySimple(map, prefix + "DetectSourceIp.", this.DetectSourceIp);
            this.SetParamSimple(map, prefix + "NextHopType", this.NextHopType);
            this.SetParamSimple(map, prefix + "NextHopDestination", this.NextHopDestination);
            this.SetParamSimple(map, prefix + "NextHopName", this.NextHopName);
            this.SetParamSimple(map, prefix + "NetDetectDescription", this.NetDetectDescription);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamArrayObj(map, prefix + "TagSet.", this.TagSet);
        }
    }
}

