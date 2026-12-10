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

    public class CreateDashboardSubscribeRequest : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// 仪表盘订阅名称。
        /// 输入限制：
        /// - 不能为空
        /// - 长度不能超过128字节
        /// - 不能包含字符'|'
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// 仪表盘Id。
        /// - 通过[获取仪表盘](https://cloud.tencent.com/document/product/614/95636)获取仪表盘Id。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DashboardId")]
        public string DashboardId{ get; set; }

        /// <summary>
        /// 订阅时间cron表达式，格式为：{秒数} {分钟} {小时} {日期} {月份} {星期}；（有效数据为：{分钟} {小时} {日期} {月份} {星期}）。
        /// - {秒数} 取值范围： 0 ~ 59 
        /// - {分钟} 取值范围： 0 ~ 59 
        /// - {小时} 取值范围： 0 ~ 23 
        /// - {日期} 取值范围： 1 ~ 31 AND (dayOfMonth最后一天： L) 
        /// - {月份} 取值范围： 1 ~ 12 
        /// - {星期} 取值范围： 0 ~ 6 【0:星期日， 6星期六】
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Cron")]
        public string Cron{ get; set; }

        /// <summary>
        /// 仪表盘订阅数据。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubscribeData")]
        public DashboardSubscribeData SubscribeData{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "DashboardId", this.DashboardId);
            this.SetParamSimple(map, prefix + "Cron", this.Cron);
            this.SetParamObj(map, prefix + "SubscribeData.", this.SubscribeData);
        }
    }
}

