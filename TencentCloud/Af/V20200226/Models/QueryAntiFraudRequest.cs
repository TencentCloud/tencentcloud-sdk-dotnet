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

namespace TencentCloud.Af.V20200226.Models
{
    using System.Collections.Generic;

    public class QueryAntiFraudRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 电话号码(五选二)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneNumber")]
        public string PhoneNumber{ get; set; }

        /// <summary>
        /// Id(五选二) 
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdNumber")]
        public string IdNumber{ get; set; }

        /// <summary>
        /// 银行卡号(五选二)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BankCardNumber")]
        public string BankCardNumber{ get; set; }

        /// <summary>
        /// 用户请求来源 IP(五选二)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("UserIp")]
        public string UserIp{ get; set; }

        /// <summary>
        /// 国际移动设备识别码，和Idfa同时传入时，只看作一个关键入参(五选二)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Imei")]
        public string Imei{ get; set; }

        /// <summary>
        /// ios 系统广告标示符，和Imei同时传入时，只看作一个关键入参(五选二)
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Idfa")]
        public string Idfa{ get; set; }

        /// <summary>
        /// 业务场景 ID，需要找技术对接
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Scene")]
        public string Scene{ get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 用户邮箱地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EmailAddress")]
        public string EmailAddress{ get; set; }

        /// <summary>
        /// 用户住址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Address")]
        public string Address{ get; set; }

        /// <summary>
        /// MAC 地址
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Mac")]
        public string Mac{ get; set; }

        /// <summary>
        /// 国际移动用户识别码
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Imsi")]
        public string Imsi{ get; set; }

        /// <summary>
        /// 关联的腾讯帐号 QQ：1；
        /// 开放帐号微信： 2；
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccountType")]
        public string AccountType{ get; set; }

        /// <summary>
        /// 可选的 QQ 或微信 openid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uid")]
        public string Uid{ get; set; }

        /// <summary>
        /// qq 或微信分配给网站或应用的 appid，用来
        /// 唯一标识网站或应用
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppIdU")]
        public string AppIdU{ get; set; }

        /// <summary>
        /// WIFI MAC
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WifiMac")]
        public string WifiMac{ get; set; }

        /// <summary>
        /// WIFI 服务集标识
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WifiSSID")]
        public string WifiSSID{ get; set; }

        /// <summary>
        /// WIFI-BSSID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WifiBSSID")]
        public string WifiBSSID{ get; set; }

        /// <summary>
        /// 业务 ID，在多个业务中使用此服务，通过此
        /// ID 区分统计数据
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BusinessId")]
        public string BusinessId{ get; set; }

        /// <summary>
        /// Id加密类型
        /// 0：不加密（默认值）
        /// 1：md5
        /// 2：sha256
        /// 3：SM3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IdCryptoType")]
        public string IdCryptoType{ get; set; }

        /// <summary>
        /// 手机号加密类型
        /// 0：不加密（默认值）
        /// 1：md5, 2：sha256
        /// 3：SM3
        /// </summary>
        [Newtonsoft.Json.JsonProperty("PhoneCryptoType")]
        public string PhoneCryptoType{ get; set; }

        /// <summary>
        /// 姓名加密类型
        /// 0：不加密（默认值）
        /// 1：md5
        /// </summary>
        [Newtonsoft.Json.JsonProperty("NameCryptoType")]
        public string NameCryptoType{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "PhoneNumber", this.PhoneNumber);
            this.SetParamSimple(map, prefix + "IdNumber", this.IdNumber);
            this.SetParamSimple(map, prefix + "BankCardNumber", this.BankCardNumber);
            this.SetParamSimple(map, prefix + "UserIp", this.UserIp);
            this.SetParamSimple(map, prefix + "Imei", this.Imei);
            this.SetParamSimple(map, prefix + "Idfa", this.Idfa);
            this.SetParamSimple(map, prefix + "Scene", this.Scene);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "EmailAddress", this.EmailAddress);
            this.SetParamSimple(map, prefix + "Address", this.Address);
            this.SetParamSimple(map, prefix + "Mac", this.Mac);
            this.SetParamSimple(map, prefix + "Imsi", this.Imsi);
            this.SetParamSimple(map, prefix + "AccountType", this.AccountType);
            this.SetParamSimple(map, prefix + "Uid", this.Uid);
            this.SetParamSimple(map, prefix + "AppIdU", this.AppIdU);
            this.SetParamSimple(map, prefix + "WifiMac", this.WifiMac);
            this.SetParamSimple(map, prefix + "WifiSSID", this.WifiSSID);
            this.SetParamSimple(map, prefix + "WifiBSSID", this.WifiBSSID);
            this.SetParamSimple(map, prefix + "BusinessId", this.BusinessId);
            this.SetParamSimple(map, prefix + "IdCryptoType", this.IdCryptoType);
            this.SetParamSimple(map, prefix + "PhoneCryptoType", this.PhoneCryptoType);
            this.SetParamSimple(map, prefix + "NameCryptoType", this.NameCryptoType);
        }
    }
}

