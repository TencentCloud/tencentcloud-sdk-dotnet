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

    public class DescribeDashboardsRequest : TencentCloud.Common.AbstractModel
    {
        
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
        /// - dashboardId 按照【仪表盘id】进行过滤，类型：String， 必选：否。
        ///     - 示例值：dashboard-522a5609-1f41-4b11-8086-5afd1d7574f5
        /// - dashboardName 按照【仪表盘名字】进行模糊搜索过滤，类型：String，必选：否。
        ///     - 示例值：业务大盘
        /// - dashboardRegion 按照【仪表盘地域】进行过滤（兼容老的仪表盘），通过云API创建的仪表盘该属性，类型：String，必选：否。
        ///     - 参考  [地域和访问域名](https://cloud.tencent.com/document/product/614/18940)
        ///     - 示例：ap-guangzhou
        /// - tagKey 按照【标签键】进行过滤，类型：String，必选：否。
        ///     - 示例值：
        ///     ```
        ///     "Filters":[
        ///         {
        ///             "Key": "tagKey",
        ///             "Values": [
        ///                 "tag-key-test"
        ///             ]
        ///         }
        ///     ]
        ///     ```
        /// 
        /// - tag:tagKey 按照【标签键值对】进行过滤。tagKey使用具体的标签键进行替换，类型：String，必选：否，
        ///     - 参考 [示例1](https://cloud.tencent.com/document/api/614/95636#4.-.E7.A4.BA.E4.BE.8B) 使用。
        ///     ```
        ///     "Filters": [
        ///         {
        ///             "Key": "tag:tag-key-test",
        ///             "Values": [
        ///                 "12"
        ///             ]
        ///         }
        ///     ]
        ///     ```
        /// 
        /// 每次请求的Filters的上限为10，Filter.Values的上限为100。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Filters")]
        public Filter[] Filters{ get; set; }

        /// <summary>
        /// 按照topicId和regionId过滤。
        /// - topicId:日志主题Id。
        ///     -  通过[获取日志主题列表](https://cloud.tencent.com/document/product/614/56454)获取日志主题Id。
        ///     - 示例值：439a5304-08f9-484b-9c4d-46ff57133816
        /// - regionId
        ///     - 1:广州
        ///     - 4:上海
        ///     - 5:中国香港
        ///     - 7:上海金融
        ///     - 8:北京
        ///     - 9:新加坡
        ///     - 11:深圳金融
        ///     - 15:硅谷
        ///     - 16:成都
        ///     - 17:法兰克福
        ///     - 18:首尔
        ///     - 19:重庆
        ///     - 22:弗吉尼亚
        ///     - 23:曼谷
        ///     - 25:东京
        ///     - 33:南京
        ///     - 36:天津
        ///     - 39:台北
        ///     - 46:北京金融
        ///     - 72:雅加达
        ///     - 74:圣保罗
        ///     - 78:上海自动驾驶云
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TopicIdRegionFilter")]
        public TopicIdAndRegion[] TopicIdRegionFilter{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Offset", this.Offset);
            this.SetParamSimple(map, prefix + "Limit", this.Limit);
            this.SetParamArrayObj(map, prefix + "Filters.", this.Filters);
            this.SetParamArrayObj(map, prefix + "TopicIdRegionFilter.", this.TopicIdRegionFilter);
        }
    }
}

