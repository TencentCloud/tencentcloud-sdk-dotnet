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

namespace TencentCloud.Tcb.V20180608.Models
{
    using System.Collections.Generic;

    public class EnvBillingInfoItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>环境ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvId")]
        public string EnvId{ get; set; }

        /// <summary>
        /// <p>tcb产品套餐ID，参考DescribePackages接口的返回值。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PackageId")]
        public string PackageId{ get; set; }

        /// <summary>
        /// <p>自动续费标记</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAutoRenew")]
        public bool? IsAutoRenew{ get; set; }

        /// <summary>
        /// <p>状态。包含以下取值：</p><li> 空字符串：初始化中</li><li> NORMAL：正常</li><li> ISOLATE：隔离</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public string Status{ get; set; }

        /// <summary>
        /// <p>支付方式。包含以下取值：</p><li> PREPAYMENT：预付费</li><li> POSTPAID：后付费</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayMode")]
        public string PayMode{ get; set; }

        /// <summary>
        /// <p>隔离时间，最近一次隔离的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsolatedTime")]
        public string IsolatedTime{ get; set; }

        /// <summary>
        /// <p>过期时间，套餐即将到期的时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// <p>创建时间，第一次接入计费方案的时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreateTime")]
        public string CreateTime{ get; set; }

        /// <summary>
        /// <p>更新时间，计费信息最近一次更新的时间。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UpdateTime")]
        public string UpdateTime{ get; set; }

        /// <summary>
        /// <p>true表示从未升级过付费版。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsAlwaysFree")]
        public bool? IsAlwaysFree{ get; set; }

        /// <summary>
        /// <p>付费渠道。</p><li> miniapp：小程序</li><li> qcloud：腾讯云</li>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PaymentChannel")]
        public string PaymentChannel{ get; set; }

        /// <summary>
        /// <p>最新的订单信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("OrderInfo")]
        public OrderInfo OrderInfo{ get; set; }

        /// <summary>
        /// <p>免费配额信息。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("FreeQuota")]
        public string FreeQuota{ get; set; }

        /// <summary>
        /// <p>是否开启 <code>超过套餐额度部分转按量付费</code></p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableOverrun")]
        public bool? EnableOverrun{ get; set; }

        /// <summary>
        /// <p>环境套餐类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtPackageType")]
        public string ExtPackageType{ get; set; }

        /// <summary>
        /// <p>是否付费期环境，可取值：yes/no。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvCharged")]
        public string EnvCharged{ get; set; }

        /// <summary>
        /// <p>是否已激活，可取值：yes/no。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvActivated")]
        public string EnvActivated{ get; set; }

        /// <summary>
        /// <p>环境QPS配置信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnvQps")]
        public QpsConfig EnvQps{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "EnvId", this.EnvId);
            this.SetParamSimple(map, prefix + "PackageId", this.PackageId);
            this.SetParamSimple(map, prefix + "IsAutoRenew", this.IsAutoRenew);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "PayMode", this.PayMode);
            this.SetParamSimple(map, prefix + "IsolatedTime", this.IsolatedTime);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "CreateTime", this.CreateTime);
            this.SetParamSimple(map, prefix + "UpdateTime", this.UpdateTime);
            this.SetParamSimple(map, prefix + "IsAlwaysFree", this.IsAlwaysFree);
            this.SetParamSimple(map, prefix + "PaymentChannel", this.PaymentChannel);
            this.SetParamObj(map, prefix + "OrderInfo.", this.OrderInfo);
            this.SetParamSimple(map, prefix + "FreeQuota", this.FreeQuota);
            this.SetParamSimple(map, prefix + "EnableOverrun", this.EnableOverrun);
            this.SetParamSimple(map, prefix + "ExtPackageType", this.ExtPackageType);
            this.SetParamSimple(map, prefix + "EnvCharged", this.EnvCharged);
            this.SetParamSimple(map, prefix + "EnvActivated", this.EnvActivated);
            this.SetParamObj(map, prefix + "EnvQps.", this.EnvQps);
        }
    }
}

