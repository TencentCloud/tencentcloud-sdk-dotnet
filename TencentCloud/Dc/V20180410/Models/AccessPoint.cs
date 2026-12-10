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

namespace TencentCloud.Dc.V20180410.Models
{
    using System.Collections.Generic;

    public class AccessPoint : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 接入点的名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPointName")]
        public string AccessPointName{ get; set; }

        /// <summary>
        /// 接入点唯一ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPointId")]
        public string AccessPointId{ get; set; }

        /// <summary>
        /// 接入点的状态。可用，不可用。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("State")]
        public string State{ get; set; }

        /// <summary>
        /// 接入点的位置。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Location")]
        public string Location{ get; set; }

        /// <summary>
        /// 接入点支持的运营商列表。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LineOperator")]
        public string[] LineOperator{ get; set; }

        /// <summary>
        /// 接入点管理的大区ID。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RegionId")]
        public string RegionId{ get; set; }

        /// <summary>
        /// 接入点可用的端口类型列表。1000BASE-T代表千兆电口，1000BASE-LX代表千兆单模光口10km，1000BASE-ZX代表千兆单模光口80km,10GBASE-LR代表万兆单模光口10km,10GBASE-ZR代表万兆单模光口80km,10GBASE-LH代表万兆单模光口40km,100GBASE-LR4代表100G单模光口10km。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailablePortType")]
        public string[] AvailablePortType{ get; set; }

        /// <summary>
        /// 接入点经纬度。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Coordinate")]
        public Coordinate Coordinate{ get; set; }

        /// <summary>
        /// 接入点所在城市。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("City")]
        public string City{ get; set; }

        /// <summary>
        /// 接入点地域名称。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Area")]
        public string Area{ get; set; }

        /// <summary>
        /// 接入点类型。VXLAN/QCPL/QCAR
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPointType")]
        public string AccessPointType{ get; set; }

        /// <summary>
        /// 端口规格信息。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AvailablePortInfo")]
        public PortSpecification[] AvailablePortInfo{ get; set; }

        /// <summary>
        /// 接入点地址。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// 是否MACsec
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsMacSec")]
        public bool? IsMacSec{ get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Version")]
        public string Version{ get; set; }

        /// <summary>
        /// 接入点业务类型，枚举值：NORMAL-标准接入点，CDZ：EZ/CDZ接入点，COOPERATIVE-合作POP
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessPointServiceType")]
        public string AccessPointServiceType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AccessPointName", this.AccessPointName);
            this.SetParamSimple(map, prefix + "AccessPointId", this.AccessPointId);
            this.SetParamSimple(map, prefix + "State", this.State);
            this.SetParamSimple(map, prefix + "Location", this.Location);
            this.SetParamArraySimple(map, prefix + "LineOperator.", this.LineOperator);
            this.SetParamSimple(map, prefix + "RegionId", this.RegionId);
            this.SetParamArraySimple(map, prefix + "AvailablePortType.", this.AvailablePortType);
            this.SetParamObj(map, prefix + "Coordinate.", this.Coordinate);
            this.SetParamSimple(map, prefix + "City", this.City);
            this.SetParamSimple(map, prefix + "Area", this.Area);
            this.SetParamSimple(map, prefix + "AccessPointType", this.AccessPointType);
            this.SetParamArrayObj(map, prefix + "AvailablePortInfo.", this.AvailablePortInfo);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "IsMacSec", this.IsMacSec);
            this.SetParamSimple(map, prefix + "Version", this.Version);
            this.SetParamSimple(map, prefix + "AccessPointServiceType", this.AccessPointServiceType);
        }
    }
}

