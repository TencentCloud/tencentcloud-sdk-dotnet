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

namespace TencentCloud.Csip.V20221121.Models
{
    using System.Collections.Generic;

    public class UserItem : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>登录用户appid</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppID")]
        public ulong? AppID{ get; set; }

        /// <summary>
        /// <p>用户类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountType")]
        public ulong? AccountType{ get; set; }

        /// <summary>
        /// <p>用户付费类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PayType")]
        public ulong? PayType{ get; set; }

        /// <summary>
        /// <p>总配额次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TotalQuota")]
        public ulong? TotalQuota{ get; set; }

        /// <summary>
        /// <p>已消耗配额次数</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CostQuota")]
        public ulong? CostQuota{ get; set; }

        /// <summary>
        /// <p>云厂商信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Providers")]
        public string[] Providers{ get; set; }

        /// <summary>
        /// <p>refresh:下次仍会刷新;expire:下次不再刷新</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaFlushType")]
        public string QuotaFlushType{ get; set; }

        /// <summary>
        /// <p>下次配额刷新时间</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaFlushTime")]
        public string QuotaFlushTime{ get; set; }

        /// <summary>
        /// <p>购买类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("QuotaSource")]
        public ulong? QuotaSource{ get; set; }

        /// <summary>
        /// <p>被共享时为共享方appid，自购或无配额时为0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromAppID")]
        public ulong? ShareFromAppID{ get; set; }

        /// <summary>
        /// <p>配额共享方账号</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ShareFromUser")]
        public string ShareFromUser{ get; set; }

        /// <summary>
        /// <p>是否试用订单</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsTrialOrder")]
        public ulong? IsTrialOrder{ get; set; }

        /// <summary>
        /// <p>是否到期30天内</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsExpireWithinOneMonth")]
        public ulong? IsExpireWithinOneMonth{ get; set; }

        /// <summary>
        /// <p>多账号场景下管理者是否购买</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ManagerHasOrder")]
        public bool? ManagerHasOrder{ get; set; }

        /// <summary>
        /// <p>自购订单是否过期</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsSelfBoughtExpired")]
        public bool? IsSelfBoughtExpired{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "AppID", this.AppID);
            this.SetParamSimple(map, prefix + "AccountType", this.AccountType);
            this.SetParamSimple(map, prefix + "PayType", this.PayType);
            this.SetParamSimple(map, prefix + "TotalQuota", this.TotalQuota);
            this.SetParamSimple(map, prefix + "CostQuota", this.CostQuota);
            this.SetParamArraySimple(map, prefix + "Providers.", this.Providers);
            this.SetParamSimple(map, prefix + "QuotaFlushType", this.QuotaFlushType);
            this.SetParamSimple(map, prefix + "QuotaFlushTime", this.QuotaFlushTime);
            this.SetParamSimple(map, prefix + "QuotaSource", this.QuotaSource);
            this.SetParamSimple(map, prefix + "ShareFromAppID", this.ShareFromAppID);
            this.SetParamSimple(map, prefix + "ShareFromUser", this.ShareFromUser);
            this.SetParamSimple(map, prefix + "IsTrialOrder", this.IsTrialOrder);
            this.SetParamSimple(map, prefix + "IsExpireWithinOneMonth", this.IsExpireWithinOneMonth);
            this.SetParamSimple(map, prefix + "ManagerHasOrder", this.ManagerHasOrder);
            this.SetParamSimple(map, prefix + "IsSelfBoughtExpired", this.IsSelfBoughtExpired);
        }
    }
}

