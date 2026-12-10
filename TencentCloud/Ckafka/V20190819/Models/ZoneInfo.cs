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

namespace TencentCloud.Ckafka.V20190819.Models
{
    using System.Collections.Generic;

    public class ZoneInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>可用区</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneId")]
        public string ZoneId{ get; set; }

        /// <summary>
        /// <p>是否内部APP</p><p>枚举值：</p><ul><li>0： 外部</li><li>1： 内部</li></ul><p>默认值：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsInternalApp")]
        public long? IsInternalApp{ get; set; }

        /// <summary>
        /// <p>应用标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AppId")]
        public long? AppId{ get; set; }

        /// <summary>
        /// <p>可用区是否售罄标识，true表示已售罄，false表示未售罄。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Flag")]
        public bool? Flag{ get; set; }

        /// <summary>
        /// <p>可用区名称</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneName")]
        public string ZoneName{ get; set; }

        /// <summary>
        /// <p>可用区状态</p><p>枚举值：</p><ul><li>3： 开启</li><li>4： 关闭</li></ul><p>可用区状态以SoldOut为准</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ZoneStatus")]
        public long? ZoneStatus{ get; set; }

        /// <summary>
        /// <p>额外标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Exflag")]
        [System.Obsolete]
        public string Exflag{ get; set; }

        /// <summary>
        /// <p>true为售罄，false为未售罄</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SoldOut")]
        public string SoldOut{ get; set; }

        /// <summary>
        /// <p>标准版售罄信息</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SalesInfo")]
        public SaleInfo[] SalesInfo{ get; set; }

        /// <summary>
        /// <p>额外标识</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExtraFlag")]
        public string ExtraFlag{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ZoneId", this.ZoneId);
            this.SetParamSimple(map, prefix + "IsInternalApp", this.IsInternalApp);
            this.SetParamSimple(map, prefix + "AppId", this.AppId);
            this.SetParamSimple(map, prefix + "Flag", this.Flag);
            this.SetParamSimple(map, prefix + "ZoneName", this.ZoneName);
            this.SetParamSimple(map, prefix + "ZoneStatus", this.ZoneStatus);
            this.SetParamSimple(map, prefix + "Exflag", this.Exflag);
            this.SetParamSimple(map, prefix + "SoldOut", this.SoldOut);
            this.SetParamArrayObj(map, prefix + "SalesInfo.", this.SalesInfo);
            this.SetParamSimple(map, prefix + "ExtraFlag", this.ExtraFlag);
        }
    }
}

