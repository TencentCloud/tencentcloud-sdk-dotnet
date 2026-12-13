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

namespace TencentCloud.Tdmq.V20200217.Models
{
    using System.Collections.Generic;

    public class CreateRocketMQVipInstanceRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>实例名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>VPC信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VpcInfo")]
        public RocketMQVpcInfo VpcInfo{ get; set; }

        /// <summary>
        /// <p>集群规格，支持规格有 1.通用型:rocket-vip-basic-0; 2.基础型:rocket-vip-basic-1; 3.标准型:rocket-vip-basic-2; 4.高阶Ⅰ型:rocket-vip-basic-3; 5.高阶Ⅱ型:rocket-vip-basic-4</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Spec")]
        public string Spec{ get; set; }

        /// <summary>
        /// <p>单节点存储空间，GB为单位，最低100GB</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StorageSize")]
        public long? StorageSize{ get; set; }

        /// <summary>
        /// <p>节点部署的可用区域ID列表，如广州一区，则是100001，具体可查询腾讯云官网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneIds")]
        public string[] ZoneIds{ get; set; }

        /// <summary>
        /// <p>通用集群规格标识，新购通用集群时必填，从 <a href="https://cloud.tencent.com/document/api/1179/127066">DescribeRocketMQGeneralSKUs</a> 接口返回的 <a href="https://cloud.tencent.com/document/api/1179/46089#GeneralSKU">GeneralSKU</a> 字段获取。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GeneralSkuCode")]
        public string GeneralSkuCode{ get; set; }

        /// <summary>
        /// <p>节点数量，创建专享集群时必填</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NodeCount")]
        public long? NodeCount{ get; set; }

        /// <summary>
        /// <p>是否开启公网</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnablePublic")]
        public bool? EnablePublic{ get; set; }

        /// <summary>
        /// <p>公网带宽，在开启公网情况下为必传字段</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Bandwidth")]
        public long? Bandwidth{ get; set; }

        /// <summary>
        /// <p>公网白名单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IpRules")]
        public PublicAccessRule[] IpRules{ get; set; }

        /// <summary>
        /// <p>公网是否按流量计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingFlow")]
        public bool? BillingFlow{ get; set; }

        /// <summary>
        /// <p>最大topic数量</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxTopicNum")]
        public long? MaxTopicNum{ get; set; }

        /// <summary>
        /// <p>计费模式</p><p>枚举值：</p><ul><li>POSTPAID： 后付费</li><li>PREPAID： 预付费</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// <p>购买时长，月为单位</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TimeSpan")]
        public long? TimeSpan{ get; set; }

        /// <summary>
        /// <p>是否自动续费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RenewFlag")]
        public long? RenewFlag{ get; set; }

        /// <summary>
        /// <p>标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public Tag[] Tags{ get; set; }

        /// <summary>
        /// <p>是否用于迁移上云，默认为false</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SupportsMigrateToCloud")]
        [System.Obsolete]
        public bool? SupportsMigrateToCloud{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamObj(map, prefix + "VpcInfo.", this.VpcInfo);
            this.SetParamSimple(map, prefix + "Spec", this.Spec);
            this.SetParamSimple(map, prefix + "StorageSize", this.StorageSize);
            this.SetParamArraySimple(map, prefix + "ZoneIds.", this.ZoneIds);
            this.SetParamSimple(map, prefix + "GeneralSkuCode", this.GeneralSkuCode);
            this.SetParamSimple(map, prefix + "NodeCount", this.NodeCount);
            this.SetParamSimple(map, prefix + "EnablePublic", this.EnablePublic);
            this.SetParamSimple(map, prefix + "Bandwidth", this.Bandwidth);
            this.SetParamArrayObj(map, prefix + "IpRules.", this.IpRules);
            this.SetParamSimple(map, prefix + "BillingFlow", this.BillingFlow);
            this.SetParamSimple(map, prefix + "MaxTopicNum", this.MaxTopicNum);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "TimeSpan", this.TimeSpan);
            this.SetParamSimple(map, prefix + "RenewFlag", this.RenewFlag);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "SupportsMigrateToCloud", this.SupportsMigrateToCloud);
        }
    }
}

