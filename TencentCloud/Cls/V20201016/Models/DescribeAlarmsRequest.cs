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

namespace TencentCloud.Cls.V20201016.Models
{
    using System.Collections.Generic;

    public class DescribeAlarmsRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// name
        /// - 按照【告警策略名称】进行过滤。
        /// - 类型：String
        /// - 必选：否
        /// - 示例：test-alarm
        /// 
        /// alarmId
        /// - 按照【告警策略ID】进行过滤。
        /// - 类型：String
        /// - 必选：否
        /// - 示例：alarm-b60cf034-c3d6-4b01-xxxx-4e877ebb4751
        /// 
        /// topicId
        /// - 按照【监控对象的日志主题ID】进行过滤。
        /// - 类型：String
        /// - 必选：否
        /// - 示例：6766f83d-659e-xxxx-a8f7-9104a1012743
        /// 
        /// enable
        /// - 按照【启用状态】进行过滤。
        /// - 类型：String
        /// - 备注：enable参数值范围: 1, t, T, TRUE, true, True, 0, f, F, FALSE, false, False。 其它值将返回参数错误信息.
        /// - 必选：否
        /// - 示例：true
        /// 
        /// 每次请求的Filters的上限为10，Filter.Values的上限为5。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 分页的偏移量，默认值为0。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public long? Offset{ get; set; }

        /// <summary>
        /// 分页单页限制数目，默认值为20，最大值100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public long? Limit{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
        }
    }
}

