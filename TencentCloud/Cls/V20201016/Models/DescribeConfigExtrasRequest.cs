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

    public class DescribeConfigExtrasRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 过滤器，支持如下选项：
        /// name
        /// - 按照【特殊采集配置名称】进行模糊匹配过滤。
        /// - 类型：String
        /// - 示例：test-config
        /// 
        /// configExtraId
        /// - 按照【特殊采集配置ID】进行过滤。
        /// - 类型：String
        /// - 示例：3b83f9d6-3a4d-47f9-9b7f-285c868b2f9a
        /// 
        /// topicId
        /// - 按照【日志主题】进行过滤。
        /// - 类型：String
        /// - 示例：3581a3be-aa41-423b-995a-54ec84da6264
        /// 
        /// machineGroupId
        /// - 按照【机器组ID】进行过滤。
        /// - 类型：String
        /// - 示例：f948972f-a063-408c-a59f-8c3230bddaf6
        /// 
        /// 每次请求的Filters的上限为10，Filter.Values的上限为5。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 分页的偏移量，默认值为0
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Offset")]
        public ulong? Offset{ get; set; }

        /// <summary>
        /// 分页单页的限制数目，默认值为20，最大值100
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Limit")]
        public ulong? Limit{ get; set; }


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

