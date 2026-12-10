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

namespace TencentCloud.Trro.V20220325.Models
{
    using System.Collections.Generic;

    public class License : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 该类型的license个数
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Count")]
        public long? Count{ get; set; }

        /// <summary>
        /// license状态：0:未绑定；1:已绑定；2:已停服；3:已退费
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public long? Status{ get; set; }

        /// <summary>
        /// 到期时间戳：s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public string ExpireTime{ get; set; }

        /// <summary>
        /// 服务时长：s
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Duration")]
        public string Duration{ get; set; }

        /// <summary>
        /// 剩余天数：天
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RemainDay")]
        public long? RemainDay{ get; set; }

        /// <summary>
        /// 该类型的licenseId列表
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LicenseIds")]
        public string[] LicenseIds{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Count", this.Count);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Duration", this.Duration);
            this.SetParamSimple(map, prefix + "RemainDay", this.RemainDay);
            this.SetParamArraySimple(map, prefix + "LicenseIds.", this.LicenseIds);
        }
    }
}

