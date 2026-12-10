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

    public class AccessKeyAlarmCount : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 访问密钥的ID
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ID")]
        public long? ID{ get; set; }

        /// <summary>
        /// 访问密钥
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKey")]
        public string AccessKey{ get; set; }

        /// <summary>
        /// 告警数量
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AlarmCount")]
        public long? AlarmCount{ get; set; }

        /// <summary>
        /// 访问密钥状态 0 禁用 1 已启用 2 已删除
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyStatus")]
        public long? AccessKeyStatus{ get; set; }

        /// <summary>
        /// AK创建时间
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AccessKeyCreateTime")]
        public string AccessKeyCreateTime{ get; set; }

        /// <summary>
        /// AK最后使用时间，从未使用过则返回“-”
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LastAccessTime")]
        public string LastAccessTime{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "ID", this.ID);
            this.SetParamSimple(map, prefix + "AccessKey", this.AccessKey);
            this.SetParamSimple(map, prefix + "AlarmCount", this.AlarmCount);
            this.SetParamSimple(map, prefix + "AccessKeyStatus", this.AccessKeyStatus);
            this.SetParamSimple(map, prefix + "AccessKeyCreateTime", this.AccessKeyCreateTime);
            this.SetParamSimple(map, prefix + "LastAccessTime", this.LastAccessTime);
        }
    }
}

