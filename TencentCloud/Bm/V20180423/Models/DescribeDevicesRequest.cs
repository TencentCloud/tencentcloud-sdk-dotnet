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

namespace TencentCloud.Bm.V20180423.Models
{
    using System.Collections.Generic;

    public class DescribeDevicesRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 偏移量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 返回数量，默认为20，最大值为100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }

        /// <summary>
        /// 机型ID，通过接口[查询设备型号(DescribeDeviceClass)](https://cloud.tencent.com/document/api/386/32911)查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceClassCode")]
        public string DeviceClassCode{ get; set; }

        /// <summary>
        /// 设备ID数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceIds")]
        public string[] InstanceIds{ get; set; }

        /// <summary>
        /// 外网IP数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WanIps")]
        public string[] WanIps{ get; set; }

        /// <summary>
        /// 内网IP数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LanIps")]
        public string[] LanIps{ get; set; }

        /// <summary>
        /// 设备名称
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Alias")]
        public string Alias{ get; set; }

        /// <summary>
        /// 模糊IP查询
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VagueIp")]
        public string VagueIp{ get; set; }

        /// <summary>
        /// 设备到期时间查询的起始时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadlineStartTime")]
        public string DeadlineStartTime{ get; set; }

        /// <summary>
        /// 设备到期时间查询的结束时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeadlineEndTime")]
        public string DeadlineEndTime{ get; set; }

        /// <summary>
        /// 自动续费标志 0:不自动续费，1:自动续费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenewFlag")]
        public ulong? AutoRenewFlag{ get; set; }

        /// <summary>
        /// 私有网络唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcId")]
        public string VpcId{ get; set; }

        /// <summary>
        /// 子网唯一ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubnetId")]
        public string SubnetId{ get; set; }

        /// <summary>
        /// 标签列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// 设备类型，取值有: compute(计算型), standard(标准型), storage(存储型) 等
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DeviceType")]
        public string DeviceType{ get; set; }

        /// <summary>
        /// 竞价实例机器的过滤。如果未指定此参数，则不做过滤。0: 查询非竞价实例的机器; 1: 查询竞价实例的机器。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsLuckyDevice")]
        public ulong? IsLuckyDevice{ get; set; }

        /// <summary>
        /// 排序字段
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderField")]
        public string OrderField{ get; set; }

        /// <summary>
        /// 排序方式，取值：0:增序(默认)，1:降序
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Order")]
        public ulong? Order{ get; set; }

        /// <summary>
        /// 按照维保方式过滤。可取值为 Maintain: 在保;  WillExpire: 即将过保; Expire: 已过保
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaintainStatus")]
        public string MaintainStatus{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamSimple(map, prefix + "DeviceClassCode", this.DeviceClassCode);
            this.SetParamArraySimple(map, prefix + "InstanceIds.", this.InstanceIds);
            this.SetParamArraySimple(map, prefix + "WanIps.", this.WanIps);
            this.SetParamArraySimple(map, prefix + "LanIps.", this.LanIps);
            this.SetParamSimple(map, prefix + "Alias", this.Alias);
            this.SetParamSimple(map, prefix + "VagueIp", this.VagueIp);
            this.SetParamSimple(map, prefix + "DeadlineStartTime", this.DeadlineStartTime);
            this.SetParamSimple(map, prefix + "DeadlineEndTime", this.DeadlineEndTime);
            this.SetParamSimple(map, prefix + "AutoRenewFlag", this.AutoRenewFlag);
            this.SetParamSimple(map, prefix + "VpcId", this.VpcId);
            this.SetParamSimple(map, prefix + "SubnetId", this.SubnetId);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "DeviceType", this.DeviceType);
            this.SetParamSimple(map, prefix + "IsLuckyDevice", this.IsLuckyDevice);
            this.SetParamSimple(map, prefix + "OrderField", this.OrderField);
            this.SetParamSimple(map, prefix + "Order", this.Order);
            this.SetParamSimple(map, prefix + "MaintainStatus", this.MaintainStatus);
        }
    }
}

