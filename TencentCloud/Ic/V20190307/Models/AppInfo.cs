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

namespace TencentCloud.Ic.V20190307.Models
{
    using System.Collections.Generic;

    public class AppInfo : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 应用ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Sdkappid")]
        public string Sdkappid{ get; set; }

        /// <summary>
        /// 应用key
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Appkey")]
        public string Appkey{ get; set; }

        /// <summary>
        /// 用户appid
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CloudAppid")]
        public string CloudAppid{ get; set; }

        /// <summary>
        /// 应用名称
        /// 注意：此字段可能返回 null，表示取不到有效值。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 应用描述
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Description")]
        public string Description{ get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("CreatedTime")]
        public string CreatedTime{ get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        [Newtonsoft.Json.JsonProperty("BizType")]
        public long? BizType{ get; set; }

        /// <summary>
        /// 用户Uin
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Uin")]
        public string Uin{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Sdkappid", this.Sdkappid);
            this.SetParamSimple(map, prefix + "Appkey", this.Appkey);
            this.SetParamSimple(map, prefix + "CloudAppid", this.CloudAppid);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Description", this.Description);
            this.SetParamSimple(map, prefix + "CreatedTime", this.CreatedTime);
            this.SetParamSimple(map, prefix + "BizType", this.BizType);
            this.SetParamSimple(map, prefix + "Uin", this.Uin);
        }
    }
}

