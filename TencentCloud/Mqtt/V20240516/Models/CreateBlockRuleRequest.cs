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

namespace TencentCloud.Mqtt.V20240516.Models
{
    using System.Collections.Generic;

    public class CreateBlockRuleRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 腾讯云MQTT实例ID，从 [DescribeInstanceList](https://cloud.tencent.com/document/api/1778/111029)接口或控制台获得。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InstanceId")]
        public string InstanceId{ get; set; }

        /// <summary>
        /// 封禁规则名，不可重复，只支持数字字母中划线
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 封禁规则类型
        ///     CLIENT_ID(1), 默认值
        ///     USERNAME(2),
        ///     IP_ADDRESS(3);
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Type")]
        public long? Type{ get; set; }

        /// <summary>
        /// 包含表达式支持*（多个字符）和？（一个字符）
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Include")]
        public string Include{ get; set; }

        /// <summary>
        /// 排除表达式支持*（多个字符）和？（一个字符），最多三条。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Excludes")]
        public string[] Excludes{ get; set; }

        /// <summary>
        /// 过期时间，毫秒级时间戳
        /// </summary>
        [Newtonsoft.Json.JsonProperty("ExpireTime")]
        public long? ExpireTime{ get; set; }

        /// <summary>
        /// 备注，最长 128 字符
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Remark")]
        public string Remark{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "InstanceId", this.InstanceId);
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "Type", this.Type);
            this.SetParamSimple(map, prefix + "Include", this.Include);
            this.SetParamArraySimple(map, prefix + "Excludes.", this.Excludes);
            this.SetParamSimple(map, prefix + "ExpireTime", this.ExpireTime);
            this.SetParamSimple(map, prefix + "Remark", this.Remark);
        }
    }
}

