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

namespace TencentCloud.Chc.V20230418.Models
{
    using System.Collections.Generic;

    public class CreateQuitWorkOrderRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 机房id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdcId")]
        public ulong? IdcId{ get; set; }

        /// <summary>
        /// 设备类型，server, netDevice, otherDevice
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// 下架选择 1.自行解决 2.由腾讯IDC负责
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StuffOption")]
        public string StuffOption{ get; set; }

        /// <summary>
        /// 关电确认 1.授权时关电 2.关电前需要确认
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsPowerOffConfirm")]
        public string IsPowerOffConfirm{ get; set; }

        /// <summary>
        /// 设备sn列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceSnList")]
        public string[] DeviceSnList{ get; set; }

        /// <summary>
        /// 交接方式 1.物流上门收货 2.客户上门自提
        /// </summary>
        [Newtonsoft.Json.JsonProperty("HandoverMethod")]
        public string HandoverMethod{ get; set; }

        /// <summary>
        /// 自行解决必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SelfOperationInfo")]
        public SelfOperation SelfOperationInfo{ get; set; }

        /// <summary>
        /// 关电前需要确认时必填
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PowerOffConfirmInfo")]
        public PowerOffConfirm PowerOffConfirmInfo{ get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }

        /// <summary>
        /// 物流上门收货必传
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LogisticsReceipt")]
        public LogisticsReceipt LogisticsReceipt{ get; set; }

        /// <summary>
        /// 客户上门自提必传
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CustomerReceipt")]
        public CustomerReceipt CustomerReceipt{ get; set; }

        /// <summary>
        /// 楼宇名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Building")]
        public string Building{ get; set; }

        /// <summary>
        /// 机房管理单元id
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdcUnitId")]
        public string IdcUnitId{ get; set; }

        /// <summary>
        /// 运营商
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Isp")]
        public string Isp{ get; set; }

        /// <summary>
        /// 放行邮件目的邮箱
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailSet")]
        public string[] EmailSet{ get; set; }

        /// <summary>
        /// 到访原因
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FactorSet")]
        public string[] FactorSet{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "IdcId", this.IdcId);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "StuffOption", this.StuffOption);
            this.SetParamSimple(map, prefix + "IsPowerOffConfirm", this.IsPowerOffConfirm);
            this.SetParamArraySimple(map, prefix + "DeviceSnList.", this.DeviceSnList);
            this.SetParamSimple(map, prefix + "HandoverMethod", this.HandoverMethod);
            this.SetParamObj(map, prefix + "SelfOperationInfo.", this.SelfOperationInfo);
            this.SetParamObj(map, prefix + "PowerOffConfirmInfo.", this.PowerOffConfirmInfo);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
            this.SetParamObj(map, prefix + "LogisticsReceipt.", this.LogisticsReceipt);
            this.SetParamObj(map, prefix + "CustomerReceipt.", this.CustomerReceipt);
            this.SetParamSimple(map, prefix + "Building", this.Building);
            this.SetParamSimple(map, prefix + "IdcUnitId", this.IdcUnitId);
            this.SetParamSimple(map, prefix + "Isp", this.Isp);
            this.SetParamArraySimple(map, prefix + "EmailSet.", this.EmailSet);
            this.SetParamArraySimple(map, prefix + "FactorSet.", this.FactorSet);
        }
    }
}

