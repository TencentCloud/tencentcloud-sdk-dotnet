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

namespace TencentCloud.Dts.V20211206.Models
{
    using System.Collections.Generic;

    public class CreateSubscribeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>订阅的数据库类型，目前支持 cynosdbmysql(tdsql-c mysql版),mariadb,mongodb,mysql,percona,tdpg(tdsql postgresql版),tdsqlpercona(tdsql mysql版)</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Product")]
        public string Product{ get; set; }

        /// <summary>
        /// <p>付费方式，枚举值：0-包年包月，1-按量计费</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayType")]
        public long? PayType{ get; set; }

        /// <summary>
        /// <p>购买时长。当 payType 为包年包月时，该项需要填，单位为月，最小值为 1，最大值为 120。不填默认1</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public long? Duration{ get; set; }

        /// <summary>
        /// <p>是否自动续费。当 payType 为包年包月时，该项需要填。枚举值：0-不自动续费，1-自动续费。默认不自动续费。按量计费设置该标识无效。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoRenew")]
        public long? AutoRenew{ get; set; }

        /// <summary>
        /// <p>购买数量,默认为1，最大为10</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

        /// <summary>
        /// <p>实例资源标签</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Tags")]
        public TagItem[] Tags{ get; set; }

        /// <summary>
        /// <p>任务名，自定义，长度限制为[1,128]</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>数据订阅版本，目前支持kafka和kafkaPro（专业版），如果不填，默认kafkaPro</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeVersion")]
        public string SubscribeVersion{ get; set; }

        /// <summary>
        /// <p>订阅实例规格，当前仅支持small、medium、large</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceClass")]
        public string InstanceClass{ get; set; }

        /// <summary>
        /// <p>购买模式，默认为buyFirst。取值为configFirst时不产生费用，仅创建一个待支付的订阅任务并返回任务id，付费模式、时长、标签等在确认购买时再指定，仅SubscribeVersion为kafkaPro时支持。</p><p>枚举值：</p><ul><li>configFirst： 先配置后购买</li><li>buyFirst： 先购买后配置，默认值</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PurchaseMode")]
        public string PurchaseMode{ get; set; }

        /// <summary>
        /// <p>源端实例的已购分片数，取值范围为[1,128]。源端为TDSQL MySQL版且按分片计费时必填，其他情况无需传入</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SrcShardCount")]
        public ulong? SrcShardCount{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Product", this.Product);
            this.SetParamSimple(map, prefix + "PayType", this.PayType);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "AutoRenew", this.AutoRenew);
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamArrayObj(map, prefix + "Tags.", this.Tags);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "SubscribeVersion", this.SubscribeVersion);
            this.SetParamSimple(map, prefix + "InstanceClass", this.InstanceClass);
            this.SetParamSimple(map, prefix + "PurchaseMode", this.PurchaseMode);
            this.SetParamSimple(map, prefix + "SrcShardCount", this.SrcShardCount);
        }
    }
}

