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

namespace TencentCloud.Lcic.V20220817.Models
{
    using System.Collections.Generic;

    public class DescribeRoomResponse : TencentCloud.Common.AbstractModel
    {
        
        /// <summary>
        /// <p>课堂名称。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Name")]
        public string Name{ get; set; }

        /// <summary>
        /// <p>预定的课堂开始时间，unix时间戳（秒）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("StartTime")]
        public ulong? StartTime{ get; set; }

        /// <summary>
        /// <p>预定的课堂结束时间，unix时间戳（秒）。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndTime")]
        public ulong? EndTime{ get; set; }

        /// <summary>
        /// <p>老师的UserId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("TeacherId")]
        public string TeacherId{ get; set; }

        /// <summary>
        /// <p>低代码互动课堂的SdkAppId。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SdkAppId")]
        public ulong? SdkAppId{ get; set; }

        /// <summary>
        /// <p>观看类型。互动观看 （默认）</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudienceType")]
        public ulong? AudienceType{ get; set; }

        /// <summary>
        /// <p>头像区域，摄像头视频画面的分辨率。可以有如下取值：<br>1 标清<br>2 高清<br>3 全高清</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Resolution")]
        public ulong? Resolution{ get; set; }

        /// <summary>
        /// <p>设置课堂同时最大可与老师进行连麦互动的人数，该参数支持正式上课/开播前调用修改房间修改。小班课取值范围[0,16]，大班课取值范围[0,1]，当取值为0时表示当前课堂/直播，不支持连麦互动。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("MaxMicNumber")]
        public ulong? MaxMicNumber{ get; set; }

        /// <summary>
        /// <p>进入课堂时是否自动连麦。可以有以下取值：<br>0 不自动连麦（需要手动申请上麦，默认值）<br>1 自动连麦</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AutoMic")]
        public ulong? AutoMic{ get; set; }

        /// <summary>
        /// <p>高音质模式。可以有以下取值：<br>0 不开启高音质（默认值）<br>1 开启高音质</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("AudioQuality")]
        public ulong? AudioQuality{ get; set; }

        /// <summary>
        /// <p>课堂子类型，可以有以下取值：videodoc 文档+视频video 纯视频</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubType")]
        public string SubType{ get; set; }

        /// <summary>
        /// <p>录制方式。</p><p>枚举值：</p><ul><li>0： 开启自动录制</li><li>1： 禁止录制</li><li>2： 开启手动录制。（仅支持页面录制，需通过startRecord、stopRecord接口控制录制的开始和结束。）</li><li>3： 信令录制。</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("DisableRecord")]
        public ulong? DisableRecord{ get; set; }

        /// <summary>
        /// <p>助教UserId列表。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Assistants")]
        public string[] Assistants{ get; set; }

        /// <summary>
        /// <p>录制地址（协议为https)。仅在房间结束后存在。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordUrl")]
        public string RecordUrl{ get; set; }

        /// <summary>
        /// <p>课堂状态。0为未开始，1为已开始，2为已结束，3为已过期。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Status")]
        public ulong? Status{ get; set; }

        /// <summary>
        /// <p>课堂绑定的群组ID</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("GroupId")]
        public string GroupId{ get; set; }

        /// <summary>
        /// <p>打开学生麦克风/摄像头的授权开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableDirectControl")]
        public ulong? EnableDirectControl{ get; set; }

        /// <summary>
        /// <p>开启专注模式。<br>0 收看全部角色音视频(默认)<br>1 只看老师和助教</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("InteractionMode")]
        public long? InteractionMode{ get; set; }

        /// <summary>
        /// <p>横竖屏。0：横屏开播（默认值）; 1：竖屏开播，当前仅支持移动端的纯视频类型</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoOrientation")]
        public ulong? VideoOrientation{ get; set; }

        /// <summary>
        /// <p>该课堂是否开启了课后评分功能。0：未开启  1：开启</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("IsGradingRequiredPostClass")]
        public long? IsGradingRequiredPostClass{ get; set; }

        /// <summary>
        /// <p>课堂类型: 0 小班课（默认值）; 1 大班课; 2 1V1 (预留参数，暂未开放); 3 圆桌会议 注：大班课的布局(layout)只有三分屏</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RoomType")]
        public long? RoomType{ get; set; }

        /// <summary>
        /// <p>录制时长</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("VideoDuration")]
        public ulong? VideoDuration{ get; set; }

        /// <summary>
        /// <p>拖堂时间：单位分钟，0为不限制(默认值), -1为不能拖堂，大于0为拖堂的时间，最大值120分钟</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EndDelayTime")]
        public long? EndDelayTime{ get; set; }

        /// <summary>
        /// <p>直播类型：0 常规（默认）1 伪直播 2 RTMP推流直播</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("LiveType")]
        public ulong? LiveType{ get; set; }

        /// <summary>
        /// <p>伪直播链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordLiveUrl")]
        public string RecordLiveUrl{ get; set; }

        /// <summary>
        /// <p>是否自动开始上课：0 不自动上课（默认） 1 自动上课 live_type=1的时候有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableAutoStart")]
        public ulong? EnableAutoStart{ get; set; }

        /// <summary>
        /// <p>录制文件背景图片，支持png、jpg、jpeg、bmp格式，暂不支持透明通道</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordBackground")]
        public string RecordBackground{ get; set; }

        /// <summary>
        /// <p>RTMP推流链接</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RTMPStreamingURL")]
        public string RTMPStreamingURL{ get; set; }

        /// <summary>
        /// <p>录制自定义场景。注意：仅recordlayout=9的时候此参数有效。需注意各类参数配置正确能够生效。不然会造成录制失败，失败后无法补救。数据内容为用户自定义场景参数，数据格式为json键值对方式，其中键值对的value为string类型。自定义场景参数的含义。如下：     scene：自定义js/css对应的场景值。如scene=recordScene，会加载 recordScene 场景对应的 js/css，这样就可以自定义录制页面的元素。     lng：录制页面对应的语种。如lng=en，则录制界面为en。（枚举值：en,zh，zh-TW，jp，ar，kr，vi）     customToken：录制页面中涉及客户自己的服务需要鉴权时进行配置。一般情况下，无需配置。</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordScene")]
        public string RecordScene{ get; set; }

        /// <summary>
        /// <p>录制自定义语言，仅recordlayout=9的时候此参数有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordLang")]
        public string RecordLang{ get; set; }

        /// <summary>
        /// <p>录制类型 0 仅录制混流（默认） ;1 录制混流+单流，该模式下除混流录制基础上，分别录制老师、台上学生的音视频流，每路录制都会产生相应的录制费用 。示例：0</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordStream")]
        public ulong? RecordStream{ get; set; }

        /// <summary>
        /// <p>录制模板。房间子类型为视频+白板（SubType=videodoc）时默认为3，房间子类型为纯视频（SubType=video）时默认为0。录制模板枚举值参考：https://cloud.tencent.com/document/product/1639/89744</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordLayout")]
        public ulong? RecordLayout{ get; set; }

        /// <summary>
        /// <p>板书截图生成类型。0 不生成板书；1 全量模式；2 单页去重模式</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("WhiteBoardSnapshotMode")]
        public ulong? WhiteBoardSnapshotMode{ get; set; }

        /// <summary>
        /// <p>字幕转写功能开关。可以有以下取值：<br>0 不开启字幕转写功能（默认值）<br>1 自动转写模式：上课自动开启，下课自动停止<br>2 手动转写模式：支持老师或者助教通过客户端API手动开启/关闭字幕转写<br>设置0和1时客户端均不展示手动开关，设置2时老师或者助教端展示字幕转写开关</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("SubtitlesTranscription")]
        public ulong? SubtitlesTranscription{ get; set; }

        /// <summary>
        /// <p>嘉宾Id列表。当圆桌会议模式（RoomType==3）时生效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("Guests")]
        public string[] Guests{ get; set; }

        /// <summary>
        /// <p>录制文件合并开关。0 关闭 1 开启 注：只有在一节课多次启用手动录制时，此功能才有效</p>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RecordMerge")]
        public ulong? RecordMerge{ get; set; }

        /// <summary>
        /// <p>转推开关</p><p>枚举值：</p><ul><li>0： 关闭</li><li>1： 开启</li></ul>
        /// </summary>
        [Newtonsoft.Json.JsonProperty("EnableLiveRelay")]
        public ulong? EnableLiveRelay{ get; set; }

        /// <summary>
        /// 唯一请求 ID，由服务端生成，每次请求都会返回（若请求因其他原因未能抵达服务端，则该次请求不会获得 RequestId）。定位问题时需要提供该次请求的 RequestId。
        /// </summary>
        [Newtonsoft.Json.JsonProperty("RequestId")]
        public string RequestId{ get; set; }


        /// <summary>
        /// For internal usage only. DO NOT USE IT.
        /// </summary>
        public override void ToMap(Dictionary<string, string> map, string prefix)
        {
            this.SetParamSimple(map, prefix + "Name", this.Name);
            this.SetParamSimple(map, prefix + "StartTime", this.StartTime);
            this.SetParamSimple(map, prefix + "EndTime", this.EndTime);
            this.SetParamSimple(map, prefix + "TeacherId", this.TeacherId);
            this.SetParamSimple(map, prefix + "SdkAppId", this.SdkAppId);
            this.SetParamSimple(map, prefix + "AudienceType", this.AudienceType);
            this.SetParamSimple(map, prefix + "Resolution", this.Resolution);
            this.SetParamSimple(map, prefix + "MaxMicNumber", this.MaxMicNumber);
            this.SetParamSimple(map, prefix + "AutoMic", this.AutoMic);
            this.SetParamSimple(map, prefix + "AudioQuality", this.AudioQuality);
            this.SetParamSimple(map, prefix + "SubType", this.SubType);
            this.SetParamSimple(map, prefix + "DisableRecord", this.DisableRecord);
            this.SetParamArraySimple(map, prefix + "Assistants.", this.Assistants);
            this.SetParamSimple(map, prefix + "RecordUrl", this.RecordUrl);
            this.SetParamSimple(map, prefix + "Status", this.Status);
            this.SetParamSimple(map, prefix + "GroupId", this.GroupId);
            this.SetParamSimple(map, prefix + "EnableDirectControl", this.EnableDirectControl);
            this.SetParamSimple(map, prefix + "InteractionMode", this.InteractionMode);
            this.SetParamSimple(map, prefix + "VideoOrientation", this.VideoOrientation);
            this.SetParamSimple(map, prefix + "IsGradingRequiredPostClass", this.IsGradingRequiredPostClass);
            this.SetParamSimple(map, prefix + "RoomType", this.RoomType);
            this.SetParamSimple(map, prefix + "VideoDuration", this.VideoDuration);
            this.SetParamSimple(map, prefix + "EndDelayTime", this.EndDelayTime);
            this.SetParamSimple(map, prefix + "LiveType", this.LiveType);
            this.SetParamSimple(map, prefix + "RecordLiveUrl", this.RecordLiveUrl);
            this.SetParamSimple(map, prefix + "EnableAutoStart", this.EnableAutoStart);
            this.SetParamSimple(map, prefix + "RecordBackground", this.RecordBackground);
            this.SetParamSimple(map, prefix + "RTMPStreamingURL", this.RTMPStreamingURL);
            this.SetParamSimple(map, prefix + "RecordScene", this.RecordScene);
            this.SetParamSimple(map, prefix + "RecordLang", this.RecordLang);
            this.SetParamSimple(map, prefix + "RecordStream", this.RecordStream);
            this.SetParamSimple(map, prefix + "RecordLayout", this.RecordLayout);
            this.SetParamSimple(map, prefix + "WhiteBoardSnapshotMode", this.WhiteBoardSnapshotMode);
            this.SetParamSimple(map, prefix + "SubtitlesTranscription", this.SubtitlesTranscription);
            this.SetParamArraySimple(map, prefix + "Guests.", this.Guests);
            this.SetParamSimple(map, prefix + "RecordMerge", this.RecordMerge);
            this.SetParamSimple(map, prefix + "EnableLiveRelay", this.EnableLiveRelay);
            this.SetParamSimple(map, prefix + "RequestId", this.RequestId);
        }
    }
}

