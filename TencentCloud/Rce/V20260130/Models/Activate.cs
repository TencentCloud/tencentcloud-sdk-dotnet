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

namespace TencentCloud.Rce.V20260130.Models
{
    using System.Collections.Generic;

    public class Activate : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 广告激活类型。示例：first_install（首次安装）、reinstall（重复安装）、upgrade（升级）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ActivationType")]
        public string ActivationType{ get; set; }

        /// <summary>
        /// 广告主标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvertiserId")]
        public string AdvertiserId{ get; set; }

        /// <summary>
        /// 广告标识符，如 OAID、IDFA、CAID 的值
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvertisingId")]
        public string AdvertisingId{ get; set; }

        /// <summary>
        /// 广告标识符类型。示例：OAID、IDFA、CAID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AdvertisingType")]
        public string AdvertisingType{ get; set; }

        /// <summary>
        /// 广告结算方式。示例：CPA、CPC、CPI、CPS、oCPX
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BillingType")]
        public string BillingType{ get; set; }

        /// <summary>
        /// 广告系列ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CampaignId")]
        public string CampaignId{ get; set; }

        /// <summary>
        /// 广告渠道标识（媒体/联盟/应用市场）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelId")]
        public string ChannelId{ get; set; }

        /// <summary>
        /// 广告渠道类型。示例：feed、app_store、alliance、agency、own
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ChannelType")]
        public string ChannelType{ get; set; }

        /// <summary>
        /// 媒体点击标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClickId")]
        public string ClickId{ get; set; }

        /// <summary>
        /// 广告点击时间，毫秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ClickTimestamp")]
        public long? ClickTimestamp{ get; set; }

        /// <summary>
        /// 与RCE-PRO约定的定制化信息。为K:V格式的对象数组
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cust")]
        public Cust[] Cust{ get; set; }

        /// <summary>
        /// 应用启动时间，毫秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstallTimestamp")]
        public long? InstallTimestamp{ get; set; }

        /// <summary>
        /// 广告子渠道标识（子渠道/渠道包）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubChannelId")]
        public string SubChannelId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ActivationType", this.ActivationType);
            this.SetParamSimple(map, prefix + "AdvertiserId", this.AdvertiserId);
            this.SetParamSimple(map, prefix + "AdvertisingId", this.AdvertisingId);
            this.SetParamSimple(map, prefix + "AdvertisingType", this.AdvertisingType);
            this.SetParamSimple(map, prefix + "BillingType", this.BillingType);
            this.SetParamSimple(map, prefix + "CampaignId", this.CampaignId);
            this.SetParamSimple(map, prefix + "ChannelId", this.ChannelId);
            this.SetParamSimple(map, prefix + "ChannelType", this.ChannelType);
            this.SetParamSimple(map, prefix + "ClickId", this.ClickId);
            this.SetParamSimple(map, prefix + "ClickTimestamp", this.ClickTimestamp);
            this.SetParamArrayObj(map, prefix + "Cust.", this.Cust);
            this.SetParamSimple(map, prefix + "InstallTimestamp", this.InstallTimestamp);
            this.SetParamSimple(map, prefix + "SubChannelId", this.SubChannelId);
        }
    }
}

